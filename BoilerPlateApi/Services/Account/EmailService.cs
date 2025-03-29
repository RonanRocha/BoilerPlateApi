using Microsoft.AspNetCore.Identity.UI.Services;

namespace BoilerPlateApi.Services.Account;

public class EmailService(ILogger<EmailService> logger) : IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
         await Task.Delay(TimeSpan.FromSeconds(3));
        logger.LogInformation($"Sending email: {email}");
    }
}