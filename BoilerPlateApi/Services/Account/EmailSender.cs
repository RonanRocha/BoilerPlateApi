using BoilerPlateApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace BoilerPlateApi.Services.Account;

public class EmailSender<TUser>(
    ILogger<EmailSender<TUser>> logger,
    IConfiguration configuration,
    LinkGenerator linkGenerator, 
    IHttpContextAccessor httpContextAccessor) : IEmailSender<TUser> where TUser : IdentityUser
{
    
    private string? appUrl = configuration.GetValue<string>("AppUrl");

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
         await Task.Delay(TimeSpan.FromSeconds(3));
        logger.LogInformation($"Sending email: {email}");
    }

    public async Task SendConfirmationLinkAsync(TUser user, string email, string confirmationLink)
    {
        var request = httpContextAccessor.HttpContext?.Request;

        if (request?.HttpContext != null)
        {
            
            var link = linkGenerator.GetUriByPage(
                request.HttpContext,
                $"/api/v{Convert.ToInt32(configuration["AuthenticationApiVersion"])}/authentication/confirmEmail",
                values: new { userId = user.Id, code = confirmationLink, changedEmail = email },
                scheme: request?.Scheme
            );
        }

        string subject = "Confirm Your Account – BoilerPlateApi";
        string body = $"<h1>Welcome to Boiler Plate Api</h1><p>Click <a href='{confirmationLink}'>here</a> to confirm your email.</p>";

        await SendEmailAsync(email, subject, body);
    
    }

    public async Task SendPasswordResetLinkAsync(TUser user, string email, string resetLink)
    {
        if (string.IsNullOrEmpty(appUrl)) throw new InvalidOperationException("app url is null");
        
        var parameters = new Dictionary<string, string?>
        {
            { "userId", email },
            { "token", resetLink }
        };

        string url = QueryHelpers.AddQueryString(appUrl, parameters);
        string subject = "Password Reset Request – BoilerPlateApi";
        string body = $"<h1>Reset Your Password</h1><p>Click <a href='{url}'>here</a> to reset your password.</p>";

        await SendEmailAsync(email, subject, body);
    }

    public async Task SendPasswordResetCodeAsync(TUser user, string email, string resetCode)
    {
        
        if (string.IsNullOrEmpty(appUrl)) throw new InvalidOperationException("app url is null");
        
        string appDomain = Path.Combine(appUrl, "account/resetPassword/");
        
        var parameters = new Dictionary<string, string?>
        {
            { "userId", email },
            { "token", resetCode }
        };

        string url = QueryHelpers.AddQueryString(appDomain, parameters);
        string subject = "Password Reset Request – BoilerPlateApi";
        string body = $"<h1>Reset Your Password</h1><p>Click <a href='{url}'>here</a> to reset your password.</p>";

        await SendEmailAsync(email, subject, body);
    }
  
}