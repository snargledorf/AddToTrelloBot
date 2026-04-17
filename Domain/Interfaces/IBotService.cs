namespace AddToTrelloInboxBot.Domain.Interfaces;

public interface IBotService
{
    Task StartReceivingAsync(CancellationToken cancellationToken);
    Task SendMessageAsync(long chatId, string text);
}
