using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot;

public class Worker(IBotService botService, ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Worker starting bot service...");
        await botService.StartReceivingAsync(stoppingToken);

        // Keep the worker alive while the bot is running
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
        
        logger.LogInformation("Worker stopping...");
    }
}
