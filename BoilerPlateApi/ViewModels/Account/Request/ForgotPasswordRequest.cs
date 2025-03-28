using System.ComponentModel.DataAnnotations;

namespace BoilerPlateApi.ViewModels.Account.Request;

public class ForgotPasswordRequest
{
    [EmailAddress]
    [Required]
    public string Email { get; set; }
}