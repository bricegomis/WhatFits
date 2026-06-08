﻿using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WhatFits.Tasks.Domain.Repositories;
using WhatFits.Tasks.Infrastructure.Persistence;

namespace WhatFits.Tasks.Infrastructure;

public static class Extensions
{
    public static IServiceCollection AddTasksInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<TasksDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Tasks")));

        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<IRecurringTaskTemplateRepository, RecurringTaskTemplateRepository>();

        return services;
    }
}
