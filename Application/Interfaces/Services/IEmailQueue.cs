using Application.DTOs.EmailDtos;

namespace Application.Interfaces.Services;

public interface IEmailQueue
{
    Task EnqueueAsync(EmailMessageDto message, CancellationToken cancellationToken = default);
    Task<EmailMessageDto> DequeueAsync(CancellationToken cancellationToken);
}
