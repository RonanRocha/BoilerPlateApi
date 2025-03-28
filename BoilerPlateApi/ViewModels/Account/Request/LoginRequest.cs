using System.ComponentModel.DataAnnotations;

namespace BoilerPlateApi.ViewModels.Account.Request;

public class LoginRequest(string email, string password)
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = email;
    [Required]
    public string Password { get; set; } = password;
}