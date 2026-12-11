using Application.DTOs.AuthDtos;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IAuthService
{
    Task<GenericResponse<bool>> RegisterAsync(RegisterDto registerDto);
    Task<GenericResponse<AuthResponseDto>> LoginAsync(LoginDto loginDto);
    Task<GenericResponse<bool>> LogOutAsync();
    Task<GenericResponse<bool>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);
    Task<GenericResponse<bool>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    Task<GenericResponse<AuthResponseDto>> ExternalLoginCallbackAsync();
}
