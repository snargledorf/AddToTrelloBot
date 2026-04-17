namespace AddToTrelloInboxBot.Application.Interfaces;

public interface ITrelloInboxService
{
    Task StartProcessingAsync(CancellationToken ct);
}
