using Microsoft.AspNetCore.Identity;

namespace BoilerPlateApi.ViewModels.Account.Results;

public class LoginResponse : SignInResult
{
    public LoginResponse(bool isMfa)
    {
        IsMfa = isMfa;
    }

    public bool IsMfa { get; private set; } = false;

    public void  AddSignInResult(SignInResult signInResult)
    {
        Succeeded =  signInResult.Succeeded;
        IsLockedOut = signInResult.IsLockedOut;
        IsNotAllowed = signInResult.IsNotAllowed;
        RequiresTwoFactor = signInResult.RequiresTwoFactor;            
    }
}