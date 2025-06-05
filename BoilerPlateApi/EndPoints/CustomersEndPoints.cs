using BoilerPlateApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BoilerPlateApi.EndPoints
{
    public static  class CustomersEndPoints
    {
        public static IEndpointConventionBuilder AddCustomersEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/v{version:apiVersion}/customers");

            group.MapGet("/", GetAllCustomers).WithTags("Customers").RequireAuthorization();
            group.MapGet("/report", GetReport).WithTags("Customers").RequireAuthorization("administrators");

            return group;
        }


        private static async Task<IResult> GetAllCustomers()
        {
            return Results.Ok("lista de clientes");
        }

        private static async Task<IResult> GetReport()
        {
            return Results.Ok("Relatório importante somente administradores podem ver");
        }

    }
}
