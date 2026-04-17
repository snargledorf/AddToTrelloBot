using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Services;

public class TrelloBoardService(
    IBotUpdateReader updateReader,
    IServiceScopeFactory scopeFactory,
    ILogger<TrelloBoardService> logger) : ITrelloBoardService
{
    public async Task StartProcessingAsync(CancellationToken ct)
    {
        logger.LogInformation("Trello Board Service starting...");

        await foreach (BotChatMessage update in updateReader.ReadUpdatesAsync(ct))
        {
            using IServiceScope scope = scopeFactory.CreateScope();
            var processor = scope.ServiceProvider.GetRequiredService<ITrelloBoardProcessor>();
            await processor.ProcessUpdateAsync(update.UserId, update.ChatId, update.Text, ct);
        }
    }
}
