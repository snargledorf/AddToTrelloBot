namespace AddToTrelloInboxBot.Application.Interfaces;

public interface ITrelloInboxService
{
    Task HandleMessageAsync(long chatId, string? text);
}
