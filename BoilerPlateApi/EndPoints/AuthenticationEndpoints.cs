using System.Security.Claims;
using Asp.Versioning.Builder;
using BoilerPlateApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BoilerPlateApi.EndPoints;

public static class AuthenticationEndpoints
{
    public static IEndpointConventionBuilder AddAuthenticationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v{version:apiVersion}/authentication");
        group.MapIdentityApi<User>().WithTags("Authentication");
        group.MapPost("/logout", Logout).WithTags("Authentication");
        
        return group;
    }

    private static async Task<IResult> Logout(SignInManager<User> signInManager, [FromBody] object? empty,
        ClaimsPrincipal user)
    {
        if (user.Identity is { IsAuthenticated: true })
        {
            await signInManager.SignOutAsync();
            return Results.Ok();
        }

        return Results.BadRequest("Something went wrong");
    }
}