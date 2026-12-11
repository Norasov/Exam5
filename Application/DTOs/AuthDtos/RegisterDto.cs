using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AuthDtos;

public class RegisterDto
{
    [MaxLength(50)] public string? FullName {get;set;}
    [Required, Length(3,50)] public string UserName {get;set;}=null!;
    [Required, EmailAddress] public string Email {get;set;}=null!;
    [Required, MinLength(6)] public string Password {get;set;}=null!;
}
