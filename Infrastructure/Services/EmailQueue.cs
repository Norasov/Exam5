using System.Threading.Channels;
using Application.DTOs.EmailDtos;
using Application.Interfaces.Services;

namespace Infrastructure.Services;

public class EmailQueue : IEmailQueue
{
    private readonly Channel<EmailMessageDto> _channel = Channel.CreateUnbounded<EmailMessageDto>();
    public async Task<EmailMessageDto> DequeueAsync(CancellationToken cancellationToken)
    {
        return await _channel.Reader.ReadAsync(cancellationToken);
    }

    public async Task EnqueueAsync(EmailMessageDto message, CancellationToken cancellationToken = default)
    {
        await _channel.Writer.WriteAsync(message,cancellationToken);
    }
}
