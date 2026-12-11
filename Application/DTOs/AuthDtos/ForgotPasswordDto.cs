using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AuthDtos;

public class ForgotPasswordDto
{
    [Required, EmailAddress] public string Email {get;set;}=null!;
}
