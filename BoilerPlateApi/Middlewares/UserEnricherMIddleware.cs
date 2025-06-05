using Serilog;
using Serilog.Context;
using System.IdentityModel.Tokens.Jwt;

namespace BoilerPlateApi.Middlewares
{
    public class UserEnricherMIddleware
    {
        private readonly RequestDelegate _next;

        public UserEnricherMIddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var userName = context.User.Identity?.IsAuthenticated == true
                ? context.User.Identity.Name
                : "Anonymous";

            // Adiciona o nome do usuário ao contexto do log
            using (LogContext.PushProperty("UserName", userName))
            {
                await _next(context);
            }
        }
    }
}
