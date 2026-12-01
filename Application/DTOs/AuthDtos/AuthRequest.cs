namespace Application.DTOs.AuthDtos;

public class AuthRequests
{
    public record AuthRequest(string Username, string Password);
}
