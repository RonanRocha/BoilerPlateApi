namespace BoilerPlateApi.Models.Account;

public class UserToken
{
    public string Token { get; set; }
    public DateTime Expiration { get; set; }
}