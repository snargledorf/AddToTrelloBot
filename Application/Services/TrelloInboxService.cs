using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Services;

public class TrelloInboxService(
    IBotUpdateReader updateReader,
    IServiceScopeFactory scopeFactory,
    ILogger<TrelloInboxService> logger) : ITrelloInboxService
{
    public async Task StartProcessingAsync(CancellationToken ct)
    {
        logger.LogInformation("Trello Inbox Service starting...");

        await foreach (BotUpdate update in updateReader.ReadUpdatesAsync(ct))
        {
            using IServiceScope scope = scopeFactory.CreateScope();
            var processor = scope.ServiceProvider.GetRequiredService<ITrelloInboxProcessor>();
            await processor.ProcessUpdateAsync(update.ChatId, update.Text, ct);
        }
    }
}
