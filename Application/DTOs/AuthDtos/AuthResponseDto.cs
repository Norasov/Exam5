namespace Application.DTOs.AuthDtos;

public class AuthResponseDto
{
    public string Token {get;set;}=null!;
    public DateTime ExpiresAt {get;set;}
    public string UserName {get;set;}=null!;
    public List<string> Roles {get;set;} = [];
}
