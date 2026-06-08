using System.Security.Claims;

namespace WhatFits.Api.Modules.Catalog;

/// <summary>Shared helper to extract the authenticated user id from the JWT.</summary>
internal static class CatalogUser
{
    public static string Id(HttpContext ctx) =>
        ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in token.");
}
