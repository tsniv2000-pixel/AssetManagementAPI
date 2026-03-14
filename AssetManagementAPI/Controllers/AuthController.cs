using Microsoft.AspNetCore.Mvc;
using AssetManagementAPI.Models;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    // Register user
    [HttpPost("register")]
    public IActionResult Register(Login login)
    {
        var result = _service.Register(login);

        return Ok(result);
    }

    // Login user
    [HttpPost("login")]
    public IActionResult Login(Login model)
    {
        var user = _service.Login(model.Username, model.Password);

        if (user == null)
            return Unauthorized("Invalid credentials");

        return Ok(user);
    }
}