namespace AddToTrelloInboxBot.Application.Interfaces;

public interface ITrelloInboxProcessor
{
    Task ProcessUpdateAsync(long chatId, string text, CancellationToken ct);
}
