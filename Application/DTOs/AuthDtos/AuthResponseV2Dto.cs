namespace Application.DTOs.AuthDtos;

public class AuthResponseV2Dto
{
    public string AccessToken {get;set;}=null!;
    public DateTime ExpiresAt {get;set;}
    public string UserName {get;set;}=null!;
    public List<string> Roles {get;set;} = [];
}
