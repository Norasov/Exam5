using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AuthDtos;

public class ResetPasswordDto
{
    [Required] public string UserId {get;set;}=null!;
    [Required] public string Token {get;set;}=null!;
    [Required, MinLength(6)] public string NewPassword {get;set;}=null!;
}
