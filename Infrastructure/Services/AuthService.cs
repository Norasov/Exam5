using System.Net;
using System.Security.Claims;
using System.Text;
using Application.DTOs.AuthDtos;
using Application.DTOs.EmailDtos;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Constants;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class AuthService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IJwtTokenGenerator jwtTokenGenerator,
    IEmailQueue emailQueue,
    IEmailSender emailSender,
    IConfiguration configuration,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly SignInManager<AppUser> _signInManager = signInManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator = jwtTokenGenerator;
    private readonly IEmailQueue _emailQueue = emailQueue;
    private readonly IEmailSender _emailSender = emailSender;
    private readonly IConfiguration _configuration = configuration;
    private readonly ILogger<AuthService> _logger = logger;

    public async Task<GenericResponse<bool>> RegisterAsync(RegisterDto registerDto)
    {
        AppUser appUser = new()
        {
            FullName = registerDto.FullName,
            UserName = registerDto.UserName.Trim(),
            Email = registerDto.Email.Trim()
        };

        var create = await _userManager.CreateAsync(appUser, registerDto.Password);

        if(!create.Succeeded)
            return GenericResponse<bool>.Fail(
                "Не удалось зарегистрировать пользователя.",
                400,
                create.Errors.Select(e => e.Description).ToList());

        await _userManager.AddToRoleAsync(appUser, AppRoles.User);

        await EnqueueWelcomeEmailAsync(appUser);

        return GenericResponse<bool>.Ok(true, "Created", 201);
    }

    public async Task<GenericResponse<AuthResponseDto>> LoginAsync(LoginDto loginDto)
    {
        var user = await _userManager.FindByNameAsync(loginDto.UserName.Trim());
        if(user is null)
            return GenericResponse<AuthResponseDto>.Fail("Неверное имя пользователя или пароль.", 401);

        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, lockoutOnFailure:true);

        if(result.IsLockedOut)
            return GenericResponse<AuthResponseDto>.Fail("Аккаунт временно заблокирован.", 423);

        if(!result.Succeeded)
            return GenericResponse<AuthResponseDto>.Fail("Неверное имя пользователя или пароль.", 401);

        return GenericResponse<AuthResponseDto>.Ok(await CreateAuthResponseAsync(user), "Вход выполнен.");
    }

    public async Task<GenericResponse<bool>> LogOutAsync()
    {
        await _signInManager.SignOutAsync();
        return GenericResponse<bool>.Ok(true, "Вы вышли из аккаунта. Удалите токен на клиенте.");
    }

    public async Task<GenericResponse<bool>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
    {
        const string message = "Если такой email существует, ссылка для сброса пароля отправлена.";

        var user = await _userManager.FindByEmailAsync(forgotPasswordDto.Email.Trim());

        // Никогда не сообщаем, существует ли email
        if(user is null)
            return GenericResponse<bool>.Ok(true, message);

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        var frontendUrl = (_configuration["App:FrontendUrl"] ?? "http://localhost:3000").TrimEnd('/');
        var resetLink = $"{frontendUrl}/reset-password?userId={Uri.EscapeDataString(user.Id)}&token={encodedToken}";

        try
        {
            await _emailSender.SendEmailAsync(
                user.Email!,
                "Сброс пароля Clinique",
                $"Чтобы задать новый пароль, перейдите по ссылке: <a href=\"{resetLink}\">{resetLink}</a>");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось отправить письмо для сброса пароля на {Email}", user.Email);
        }

        return GenericResponse<bool>.Ok(true, message);
    }

    public async Task<GenericResponse<bool>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
    {
        var user = await _userManager.FindByIdAsync(resetPasswordDto.UserId);
        if(user is null)
            return GenericResponse<bool>.Fail("Неверный запрос.");

        string token;
        try
        {
            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(resetPasswordDto.Token));
        }
        catch (FormatException)
        {
            return GenericResponse<bool>.Fail("Неверный или просроченный токен.");
        }

        // Identity проверяет токен (срок + одноразовость) и обновляет хэш пароля
        var reset = await _userManager.ResetPasswordAsync(user, token, resetPasswordDto.NewPassword);
        if(!reset.Succeeded)
            return GenericResponse<bool>.Fail(
                "Не удалось сбросить пароль.",
                400,
                reset.Errors.Select(e => e.Description).ToList());

        return GenericResponse<bool>.Ok(true, "Пароль успешно изменён.");
    }

    public async Task<GenericResponse<AuthResponseDto>> ExternalLoginCallbackAsync()
    {
        // Данные, которые прислал Google/Facebook
        var info = await _signInManager.GetExternalLoginInfoAsync();
        if(info is null)
            return GenericResponse<AuthResponseDto>.Fail("Данные внешнего входа не найдены.");

        var user = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);

        if(user is null)
        {
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            if(string.IsNullOrWhiteSpace(email))
                return GenericResponse<AuthResponseDto>.Fail("Провайдер не передал email.");

            user = await _userManager.FindByEmailAsync(email);

            if(user is null)
            {
                // Первый вход через этого провайдера — создаём аккаунт без пароля
                user = new AppUser
                {
                    FullName = info.Principal.FindFirstValue(ClaimTypes.Name),
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var create = await _userManager.CreateAsync(user);
                if(!create.Succeeded)
                    return GenericResponse<AuthResponseDto>.Fail(
                        "Не удалось создать пользователя.",
                        400,
                        create.Errors.Select(e => e.Description).ToList());

                await _userManager.AddToRoleAsync(user, AppRoles.User);
                await EnqueueWelcomeEmailAsync(user);
            }

            // Привязываем внешний логин к локальному аккаунту
            var link = await _userManager.AddLoginAsync(user, info);
            if(!link.Succeeded)
                return GenericResponse<AuthResponseDto>.Fail(
                    "Не удалось привязать внешний вход.",
                    400,
                    link.Errors.Select(e => e.Description).ToList());
        }

        // Временная external cookie больше не нужна — дальше работаем по JWT
        await _signInManager.SignOutAsync();

        return GenericResponse<AuthResponseDto>.Ok(await CreateAuthResponseAsync(user), "Вход выполнен.");
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(AppUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var claims = await _userManager.GetClaimsAsync(user);

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(user.Id, user.UserName!, user.Email, roles, claims);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserName = user.UserName!,
            Roles = roles.ToList()
        };
    }

    private async Task EnqueueWelcomeEmailAsync(AppUser user)
    {
        var name = WebUtility.HtmlEncode(user.FullName ?? user.UserName);

        // Письмо не отправляется в запросе — его заберёт EmailSenderWorker
        await _emailQueue.EnqueueAsync(new EmailMessageDto
        {
            To = user.Email!,
            Subject = "Добро пожаловать в Clinique!",
            Body = $"Здравствуйте, {name}! Вы успешно зарегистрировались в Clinique."
        });
    }
}
