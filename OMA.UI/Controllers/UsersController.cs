using Microsoft.AspNetCore.Mvc;
using OMA.BLL.Abstract;
using OMA.BLL.DTOs;

namespace OMA.UI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _userService.GetAllAsync());

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
    {
        var user = await _userService.RegisterAsync(dto);
        if (user == null)
            return Conflict(new { error = "Email already exists" });
        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
    {
        var user = await _userService.LoginAsync(dto);
        if (user == null)
            return Unauthorized(new { error = "Invalid email or password" });
        return Ok(user);
    }
}
