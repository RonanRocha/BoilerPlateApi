using System.ComponentModel.DataAnnotations;

namespace BoilerPlateApi.ViewModels.Account.Request;

public class RegisterRequest(string name, string email, string password)
{
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = name;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = email;
    [Required]
    public string Password { get; set; } = password;
}