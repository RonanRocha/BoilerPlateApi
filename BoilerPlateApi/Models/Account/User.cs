using Microsoft.AspNetCore.Identity;

namespace BoilerPlateApi.Models.Account;

public class User : IdentityUser
{
    public string Name { get; set; }
}