using System.Threading.Channels;
using TruckTrack.Core.Service;

namespace TruckTrack.Api.Workers;

public class PasswordResetWorker(
    Channel<string> queue,
    IServiceScopeFactory scopeFactory,
    ILogger<PasswordResetWorker> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        await foreach (var email in
            queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = scopeFactory.CreateScope();

                var authService = scope.ServiceProvider
                    .GetRequiredService<IAuthService>();

                await authService.SendResetLinkAsync(email);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    "Reset email failed. Type: {Type}, Cause: {Cause}",
                    ex.GetType().Name,
                    ex.GetBaseException().GetType().Name);
            }
        }
    }
}