using BoilerPlateApi.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BoilerPlateApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginViewModel loginViewModel)
    {
        await Task.Delay(1000);
        return Ok(new { UserName = loginViewModel.Email, Password = loginViewModel.Password });
    }
    
    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] RegisterViewModel loginViewModel)
    {
        await Task.Delay(1000);
        return Ok(new { UserName = loginViewModel.Email, Password = loginViewModel.Password });
    }
}