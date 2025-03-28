using BoilerPlateApi.Interfaces.Account;
using BoilerPlateApi.Models.Account;
using BoilerPlateApi.ViewModels.Account.Request;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace BoilerPlateApi.Controllers.Account;

[Route("api/[controller]")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly ITokenService _tokenService;

    public AuthenticationController(IAuthenticationService authenticationService, ITokenService tokenService)
    {
        _authenticationService = authenticationService;
        _tokenService = tokenService;
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState.Select(x => x.Value?.Errors));

            SignInResult result =
                await _authenticationService.AuthenticateAsync(loginRequest.Email, loginRequest.Password);

            if (result.RequiresTwoFactor)
            {
                return Ok("We sent confirmation in your e-mail");
            }

            if (!result.Succeeded) return BadRequest("Failed login attempt");

            User? user = await _authenticationService.GetUserAsync(loginRequest.Email);

            if (user == null) return BadRequest("Failed to login");

            UserToken? userToken = await _tokenService.GenerateTokenAsync(user);

            return Ok(userToken);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest registerRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.Select(x => x.Value?.Errors));

        var result = await _authenticationService.RegisterUserAsync(registerRequest.Name, registerRequest.Email,
            registerRequest.Password);

        if (!result) return BadRequest("Failed register attempt");

        return Ok("Register successfuly");
    }

    [HttpGet("ConfirmEmail")]
    public async Task<IActionResult> ConfirmEmail(string token, string email)
    {
        if (String.IsNullOrEmpty(token) || String.IsNullOrEmpty(email))
            return BadRequest("Failed to confirm email");

        var result = await _authenticationService.ConfirmEmailAsync(token, email);

        if (result.Succeeded) return Ok("Email confirmed successfuly");

        return BadRequest("Failed to confirm email");
    }

    [HttpPost("LoginMfa")]
    public async Task<IActionResult> LoginMfa([FromBody] LoginMfaRequest loginMfaRequest)
    {

        try
        {
            if (ModelState.IsValid)
            {
                var result = await _authenticationService.LoginMfaAsync(loginMfaRequest.Code, "Email");

                if (!result.Succeeded) return BadRequest("Failed login attempt");

                User? user = await _authenticationService.GetUserAsync(loginMfaRequest.Email);
            
                if (user == null) return BadRequest("Failed to login attempt");
            
                UserToken userToken = await _tokenService.GenerateTokenAsync(user);
                
                return Ok(userToken);
            }

            return BadRequest("Failed login attenpt");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("ForgotPassword")]
    public IActionResult ForgotPassword([FromBody] ForgotPasswordRequest forgotPasswordRequest)
    {
        if (ModelState.IsValid)
        {
            // BackgroundJob.Enqueue("resetpasswordqueue", () =>
            //     _authenticationService.ResetPasswordAsync(command.Email)
            // );
        }

        return Ok("Instructions to change password as sent to email");
    }

    [HttpGet("ResetPassword")]
    public async Task<IActionResult> ResetPassword(string token, string email)
    {
        return Ok(new { token = token, email = email });
    }

    [HttpPost("ChangePassword")]
    public async Task<IActionResult> ChangePassword([FromBody] ResetPasswordRequest resetPasswordRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.Select(x => x.Value?.Errors));

        IdentityResult result =
            await _authenticationService.ChangePasswordAsync(resetPasswordRequest.Email, resetPasswordRequest.Password, resetPasswordRequest.Token);
        if (!result.Succeeded) return BadRequest("Something is wrong");
        return Ok("Password changed successfuly");
    }
}