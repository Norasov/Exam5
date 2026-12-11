using Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundServices;

public class EmailSenderWorker(
    IEmailQueue emailQueue,
    IServiceScopeFactory scopeFactory,
    ILogger<EmailSenderWorker> logger):BackgroundService
{
    private readonly IEmailQueue _emailQueue = emailQueue;
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly ILogger<EmailSenderWorker> _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var email = await _emailQueue.DequeueAsync(stoppingToken);

            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

                await emailSender.SendEmailAsync(email.To, email.Subject, email.Body);
                _logger.LogInformation("Письмо отправлено на {To}", email.To);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Не удалось отправить письмо на {To}", email.To);
            }
        }
    }
}
