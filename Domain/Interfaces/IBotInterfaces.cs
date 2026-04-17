using AddToTrelloInboxBot.Domain.Entities;

namespace AddToTrelloInboxBot.Domain.Interfaces;

public interface IBotUpdateReader
{
    IAsyncEnumerable<BotUpdate> ReadUpdatesAsync(CancellationToken ct);
}

public interface IBotClient
{
    Task SendMessageAsync(long chatId, string text, CancellationToken cancellationToken = default);
}
