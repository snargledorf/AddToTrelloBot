using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Strategies;

public class ForwardToTrelloStrategy(
    IBotClient botClient, 
    IEmailSender emailSender, 
    ILogger<ForwardToTrelloStrategy> logger) : IUpdateStrategy
{
    public int Priority => 100;

    public bool CanHandle(string text, ChatSession? session) => true;

    public async Task HandleAsync(long chatId, string text, ChatSession? session, CancellationToken ct)
    {
        if (session?.TrelloEmail == null) return;

        try
        {
            await emailSender.SendEmailAsync(session.TrelloEmail, text, text);
            await botClient.SendMessageAsync(chatId, "Card added to Trello!", ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email to {Email}", session.TrelloEmail);
            await botClient.SendMessageAsync(chatId, "Failed to add card to Trello. Please check your configuration.", ct);
        }
    }
}
