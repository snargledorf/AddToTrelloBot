using AddToTrelloInboxBot.Application.Interfaces;

namespace AddToTrelloInboxBot;

public class Worker(ITrelloBoardService trelloService, ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Worker starting...");

        try
        {
            await trelloService.StartProcessingAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Worker stopping...");
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Worker crashed due to unhandled exception");
        }
    }
}
