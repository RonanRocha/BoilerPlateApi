namespace BoilerPlateApi.ViewModels;

public class LoginViewModel(string email, string password)
{
    public string Email { get; set; } = email;
    public string Password { get; set; } = password;
}