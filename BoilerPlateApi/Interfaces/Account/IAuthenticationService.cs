using System.Security.Claims;
using BoilerPlateApi.Models.Account;
using Microsoft.AspNetCore.Identity;

namespace BoilerPlateApi.Interfaces.Account;

public interface IAuthenticationService
{
    Task<SignInResult> AuthenticateAsync(string email, string password);
    Task<bool> RegisterUserAsync(string name, string email, string password);
    Task<IdentityResult> ConfirmEmailAsync(string token, string email);
    Task<User?> GetUserAsync(string email);  
    Task<IList<Claim>> GetUserClaimsAsync(User user);
    Task<IList<string>> GetUserRolesAsync(User user);
    Task<SignInResult> LoginMfaAsync(string code, string provider);
    Task ResetPasswordAsync(string email);
    Task<IdentityResult> ChangePasswordAsync(string email, string password, string token);
    Task LogoutAsync();
    Task<IList<string>> GetValidMfaProviders(User user);


}