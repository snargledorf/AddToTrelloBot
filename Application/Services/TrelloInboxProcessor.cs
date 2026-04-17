using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Services;

public class TrelloInboxProcessor(
    IChatSessionRepository repository,
    IEmailSender emailSender,
    IBotClient botClient,
    ILogger<TrelloInboxProcessor> logger) : ITrelloInboxProcessor
{
    public async Task ProcessUpdateAsync(long chatId, string text, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(text)) 
            return;

        ChatSession? session = await repository.GetByChatIdAsync(chatId);

        if (text.StartsWith("/start"))
        {
            await SendResponseAsync(chatId, "Welcome! Please send your Trello Inbox email address first to configure this chat.");
            return;
        }

        if (text.Contains("@") && text.Contains("trello.com"))
        {
            session ??= new ChatSession { ChatId = chatId };
            session.TrelloEmail = text.Trim();
            await repository.UpsertAsync(session);
            await SendResponseAsync(chatId, $"Trello Inbox email configured to: {session.TrelloEmail}");
            return;
        }

        if (session?.TrelloEmail == null)
        {
            await SendResponseAsync(chatId, "Please configure your Trello Inbox email address first by sending it to me.");
            return;
        }

        // Forward message to Trello
        try
        {
            await emailSender.SendEmailAsync(session.TrelloEmail, text, text);
            await SendResponseAsync(chatId, "Card added to Trello!");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email to {Email}", session.TrelloEmail);
            await SendResponseAsync(chatId, "Failed to add card to Trello. Please check your configuration.");
        }
    }

    private async Task SendResponseAsync(long chatId, string message)
    {
        await botClient.SendMessageAsync(chatId, message);
    }
}
