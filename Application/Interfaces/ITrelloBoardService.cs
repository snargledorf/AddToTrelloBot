namespace AddToTrelloBot.Application.Interfaces;

public interface ITrelloBoardService
{
    Task StartProcessingAsync(CancellationToken ct);
}

