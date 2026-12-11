using System.Security.Claims;
using API.Extensions;
using Application.DTOs.AuthDtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController(IAuthService service, SignInManager<AppUser> signInManager) : ControllerBase
{
    private readonly IAuthService _service = service;
    private readonly SignInManager<AppUser> _signInManager = signInManager;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto registerDto)
    {
        var register = await _service.RegisterAsync(registerDto);
        return this.ToActionResult(register);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var login = await _service.LoginAsync(loginDto);
        return this.ToActionResult(login);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var logout = await _service.LogOutAsync();
        return this.ToActionResult(logout);
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto forgotPasswordDto)
    {
        var forgot = await _service.ForgotPasswordAsync(forgotPasswordDto);
        return this.ToActionResult(forgot);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
    {
        var reset = await _service.ResetPasswordAsync(resetPasswordDto);
        return this.ToActionResult(reset);
    }

    // Открывать в браузере: /api/v1/auth/external-login?provider=Google
    [HttpGet("external-login")]
    public async Task<IActionResult> ExternalLogin(string provider)
    {
        var schemes = await _signInManager.GetExternalAuthenticationSchemesAsync();
        var scheme = schemes.FirstOrDefault(s => s.Name.Equals(provider, StringComparison.OrdinalIgnoreCase));
        if(scheme is null)
            return this.ToActionResult(GenericResponse<bool>.Fail("Такой провайдер не настроен.", 404));

        var redirectUrl = Url.Action(nameof(ExternalLoginCallback), new { version = "1" });
        var properties = _signInManager.ConfigureExternalAuthenticationProperties(scheme.Name, redirectUrl);

        return Challenge(properties, scheme.Name);
    }

    [HttpGet("external-login-callback")]
    public async Task<IActionResult> ExternalLoginCallback()
    {
        var login = await _service.ExternalLoginCallbackAsync();
        return this.ToActionResult(login);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
            UserName = User.FindFirstValue(ClaimTypes.Name),
            Role = User.FindFirstValue(ClaimTypes.Role)
        });
    }
}
