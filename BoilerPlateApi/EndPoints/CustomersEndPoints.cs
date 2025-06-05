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

            return group;
        }


        private static async Task<IResult> GetAllCustomers()
        {
            return Results.Ok("lista de clientes");
        }


    }
}
