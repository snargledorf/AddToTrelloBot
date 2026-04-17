namespace AddToTrelloInboxBot.Application.Interfaces;

public interface ITrelloBoardProcessor
{
    Task ProcessUpdateAsync(long userId, long chatId, string text, CancellationToken ct);
}
