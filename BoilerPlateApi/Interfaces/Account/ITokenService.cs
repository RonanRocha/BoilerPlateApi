using BoilerPlateApi.Models.Account;

namespace BoilerPlateApi.Interfaces.Account;

public interface ITokenService
{
    Task<UserToken> GenerateTokenAsync(User user);
}