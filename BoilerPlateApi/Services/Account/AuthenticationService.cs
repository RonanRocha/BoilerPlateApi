using System.Security.Claims;
using BoilerPlateApi.Interfaces.Account;
using BoilerPlateApi.Models.Account;
using BoilerPlateApi.ViewModels.Account.Results;
using Microsoft.AspNetCore.Identity;

namespace BoilerPlateApi.Services.Account;

public class AuthenticationService(
    ILogger<AuthenticationService> logger,
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager,
    SignInManager<User> signInManager,
    IConfiguration configuration
)
    : IAuthenticationService
{
    public async Task<SignInResult> AuthenticateAsync(string email, string password)
    {
        SignInResult signInResult;

        try
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null) throw new Exception("Something is wrong");

            if (user.TwoFactorEnabled)
            {
                await LogoutAsync();

                signInResult = await signInManager.PasswordSignInAsync(user, password, false, false);

                if (signInResult.RequiresTwoFactor)
                {
                    var token = await userManager.GenerateTwoFactorTokenAsync(user, "Email");

                    // BackgroundJob.Enqueue("mfaqueue", () =>
                    //     _emailService.Send(user.Email, "Cofirm code", $" this is your token {token}")
                    // );


                    return signInResult;
                }

                return signInResult;
            }

            return await signInManager.PasswordSignInAsync(email, password, false, false);
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            return new LoginResponse(false);
        }
    }

    public async Task<bool> RegisterUserAsync(string name, string email, string password)
    {
        try
        {
            var applicationUser = new User
            {
                Email = email,
                UserName = email,
                Name = name
            };

            var result = await userManager.CreateAsync(applicationUser, password);

            if (!result.Succeeded) return false;

            var claims = new List<Claim>();
            claims.Add(new Claim("Permission", "CanRead"));
            claims.Add(new Claim("Permission", "CanWrite"));

            await userManager.AddToRoleAsync(applicationUser, "User");
            await userManager.AddClaimsAsync(applicationUser, claims);
            await signInManager.SignInAsync(applicationUser, isPersistent: false);

            var user = await userManager.FindByEmailAsync(applicationUser.Email);
            if (user == null)   throw new Exception("Something is wrong");
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);

            // BackgroundJob.Enqueue("confirmemailqueue", () =>
            //     _emailService.Send(user.Email, "Cofirm email", $" this is your token {token}")
            // );

            return result.Succeeded;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return false;
        }
    }

    public async Task<IdentityResult> ConfirmEmailAsync(string token, string email)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user == null) throw new Exception("Something is wrong");

        return await userManager.ConfirmEmailAsync(user, token);
    }

    public async Task<User?> GetUserAsync(string email)
    {
        return await userManager.FindByEmailAsync(email);
    }

    public async Task<IList<Claim>> GetUserClaimsAsync(User user)
    {
        return await userManager.GetClaimsAsync(user);
    }
    
    public async Task<IList<string>> GetUserRolesAsync(User user)
    {
        return await userManager.GetRolesAsync(user);
    }

    public async Task<SignInResult> LoginMfaAsync(string code, string provider)
    {
        return await signInManager.TwoFactorSignInAsync(provider, code, false, false);
    }

    public async Task ResetPasswordAsync(string email)
    {
        try
        {
            if (string.IsNullOrEmpty(email)) await Task.CompletedTask;
            ;

            User? user = await userManager.FindByEmailAsync(email);

            if (user == null) return;

            var token = await userManager.GeneratePasswordResetTokenAsync(user);

            var host = configuration["BaseHost"];

            var link = $"{host}/api/authentication/resetpassword?token={token}&email={user.Email}";

            // BackgroundJob.Enqueue("confirmemailqueue", () =>
            //     _emailService.Send(user.Email, "Recovery password", link)
            // );

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            await Task.CompletedTask;
        }
    }

    public async Task<IdentityResult> ChangePasswordAsync(string email, string password, string token)
    {
        IdentityResult result;

        try
        {
            User? user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                List<IdentityError> errors = new List<IdentityError>();
                errors.Add(new IdentityError { Code = "InvalidEmail", Description = "Invalid Email" });
                result = IdentityResult.Failed(errors.ToArray());
                return result;
            }

            result = await userManager.ResetPasswordAsync(user, token, password);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            var errors = new List<IdentityError>();
            errors.Add(new IdentityError { Code = "ChangePasswordExcpetion", Description = $"{ex.Message}" });
            result = IdentityResult.Failed(errors.ToArray());
            return result;
        }
    }
    public async Task LogoutAsync()
    {
        await signInManager.SignOutAsync();
    }

    public async Task<IList<string>> GetValidMfaProviders(User user)
    {
     return await userManager.GetValidTwoFactorProvidersAsync(user);
    }
}