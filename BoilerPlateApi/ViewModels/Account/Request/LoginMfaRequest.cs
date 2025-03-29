using System.ComponentModel.DataAnnotations;

namespace BoilerPlateApi.ViewModels.Account.Request;

public class LoginMfaRequest
{
    [EmailAddress]
    [Required]
    public string Email { get; set; }
    [Required]
    public string Code { get; set; }
    
    [Required]
    public string Provider { get; set; }
}