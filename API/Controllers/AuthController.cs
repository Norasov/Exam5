using Application.Services;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Application.DTOs.AuthDtos.AuthRequests;
using static Application.DTOs.AuthDtos.AuthResponses;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly TokenService _tokenService;
    public readonly PasswordHasher<User> _hasher = new();

    public AuthController(AppDbContext context, TokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Username и password объязательны.");

        var exists = await _context.Users.AnyAsync(u => u.UserName == request.Username);

        if (exists)
            return Conflict("Такой пользователь уже существует");

        var user = new User { UserName = request.Username };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Регистрация прошла успешно" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Username и Password обязательны" });

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == request.Username);
        if (user is null)
            return Unauthorized(new { message = "Неверное имя пользователя или пароль" });

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Неверное имя пользователя или пароль" });

        var token = _tokenService.CreateToken(user);
        return Ok(new AuthResponse(token));
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Вы вышли из системы. Удалите токен на клиенте." });
    }
}
