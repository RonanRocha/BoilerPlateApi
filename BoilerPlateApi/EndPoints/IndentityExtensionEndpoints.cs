using System.Security.Claims;
using Asp.Versioning.Builder;
using BoilerPlateApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BoilerPlateApi.EndPoints;

public static  class IndentityExtensionEndpoints
{
    public static void  AddIdentityExtensionEndpoints(this IEndpointRouteBuilder app, ApiVersionSet apiVersionSet)
    {
        app.MapPost("/api/v{version:apiVersion}/authentication/logout",
                async (SignInManager<User> signInManager, [FromBody] object? empty, ClaimsPrincipal user) =>
                {
                    if (user.Identity is { IsAuthenticated: true })
                    {
                        await signInManager.SignOutAsync();
                        return Results.Ok();
                    }
                    
                    return Results.BadRequest();
                })
            .WithApiVersionSet(apiVersionSet)
            .MapToApiVersion(1.0);
    }
}