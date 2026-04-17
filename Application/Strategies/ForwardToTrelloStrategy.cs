using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Strategies;

public class ForwardToTrelloStrategy(
    IBotClient botClient, 
    IEmailSender emailSender,
    IMessageParser messageParser,
    ILogger<ForwardToTrelloStrategy> logger) : IUpdateStrategy
{
    public int Priority => 100;

    public bool CanHandle(string text, ChatSession? session) => !string.IsNullOrEmpty(session?.TrelloEmail);

    public async Task HandleAsync(long userId, long chatId, string text, ChatSession? session, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(session?.TrelloEmail)) return;

        try
        {
            (string subject, string body) = messageParser.Parse(text);
            
            await emailSender.SendEmailAsync(session.TrelloEmail, subject, body);
            await botClient.SendMessageAsync(chatId, "Card added to Trello!", ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email to {Email}", session.TrelloEmail);
            await botClient.SendMessageAsync(chatId, "Failed to add card to Trello. Please check your configuration.", ct);
        }
    }
}
