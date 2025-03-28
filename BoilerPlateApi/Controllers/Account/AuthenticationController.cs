using BoilerPlateApi.ViewModels;
using BoilerPlateApi.ViewModels.Account.Request;
using Microsoft.AspNetCore.Mvc;

namespace BoilerPlateApi.Controllers.Account;

[Route("api/[controller]")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
    {
        await Task.Delay(1000);
        return Ok();
    }
    
    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest registerRequest)
    {
        await Task.Delay(1000);
        return Ok();
    }
}