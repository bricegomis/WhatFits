﻿using System.Text.Json.Serialization;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Scalar.AspNetCore;
using WhatFits.Api.Modules.Catalog;
using WhatFits.Api.Modules.Tasks;
using WhatFits.Api.OpenApi;
using WhatFits.Catalog.Application;
using WhatFits.Catalog.Infrastructure;
using WhatFits.Catalog.Infrastructure.Persistence;
using WhatFits.Tasks.Application;
using WhatFits.Tasks.Infrastructure;
using WhatFits.Tasks.Infrastructure.Jobs;
using WhatFits.Tasks.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ── Auth ─────────────────────────────────────────────────────────────────────
// JWT validation delegated entirely to Auth0 — no auth logic in the app.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = $"https://{builder.Configuration["Auth0:Domain"]}/";
        options.Audience = builder.Configuration["Auth0:Audience"];
    });

builder.Services.AddAuthorization();

// ── JSON ──────────────────────────────────────────────────────────────────────
// Serialize/deserialize enums as strings (e.g. "Weekly" instead of 0)
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// ── CORS ──────────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(builder.Configuration["Cors:AllowedOrigin"] ?? "http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader()));

// ── Modules ───────────────────────────────────────────────────────────────────
// To add a new module: builder.Services.AddHabitsApplication(); etc.
builder.Services.AddTasksApplication();
builder.Services.AddTasksInfrastructure(builder.Configuration);
builder.Services.AddCatalogApplication();
builder.Services.AddCatalogInfrastructure(builder.Configuration);

// ── Hangfire ──────────────────────────────────────────────────────────────────
// Uses the same PostgreSQL DB as the Tasks module (dedicated "hangfire" schema).
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(c =>
        c.UseNpgsqlConnection(builder.Configuration.GetConnectionString("Tasks"))));

builder.Services.AddHangfireServer();

// ── OpenAPI (native .NET 10 + Scalar UI) ─────────────────────────────────────
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

var app = builder.Build();

// ── DB: create each module's schema/tables on startup if missing ──────────────
// Each module owns an isolated PostgreSQL schema on the same database. EnsureCreated()
// can't be used per-context here: it checks for tables database-wide, so only the first
// context would ever create its tables. Instead we create a context's tables only when
// its own schema is still empty.
using (var scope = app.Services.CreateScope())
{
    EnsureModuleSchema(scope.ServiceProvider.GetRequiredService<TasksDbContext>(), "tasks");
    EnsureModuleSchema(scope.ServiceProvider.GetRequiredService<CatalogDbContext>(), "catalog");
}

static void EnsureModuleSchema(DbContext db, string schema)
{
    var creator = (RelationalDatabaseCreator)db.GetService<IDatabaseCreator>();
    if (!creator.Exists())
        creator.Create();

    var hasTables = db.Database
        .SqlQueryRaw<int>(
            "SELECT COUNT(*)::int AS \"Value\" FROM information_schema.tables WHERE table_schema = {0}",
            schema)
        .AsEnumerable()
        .First() > 0;

    if (!hasTables)
        creator.CreateTables();
}

// ── Middleware ────────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    // OpenAPI spec: GET /openapi/v1.json
    app.MapOpenApi();
    // Scalar UI: http://localhost:5000/scalar/v1
    app.MapScalarApiReference(options => options
        .AddPreferredSecuritySchemes("Auth0")
        .AddAuthorizationCodeFlow("Auth0", flow =>
        {
            flow.ClientId = builder.Configuration["Auth0:ClientId"] ?? string.Empty;
            flow.Pkce = Pkce.Sha256;
        })
        .WithPersistentAuthentication()
    );
    // Hangfire dashboard: http://localhost:5000/hangfire (dev only)
    app.MapHangfireDashboard("/hangfire");
}

// ── Hangfire recurring jobs ───────────────────────────────────────────────────
var recurringJobs = app.Services.GetRequiredService<IRecurringJobManager>();
recurringJobs.AddOrUpdate<RecurringTaskJob>(
    RecurringTaskJob.JobId,
    job => job.ProcessAsync(),
    Cron.Daily()); // Chaque jour à 00:00 UTC — idempotent par période

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// ── Routes ────────────────────────────────────────────────────────────────────
app.MapGet("/", () => new { status = "ok", message = "WhatFits API is running" });
app.MapTasksEndpoints();
app.MapRecurringTaskTemplatesEndpoints();
app.MapIngredientsEndpoints();
app.MapProductsEndpoints();
app.MapStoresEndpoints();
app.MapRecipesEndpoints();
app.MapReceiptsEndpoints();
// To add a new module: app.MapHabitsEndpoints(); etc.

app.Run();
