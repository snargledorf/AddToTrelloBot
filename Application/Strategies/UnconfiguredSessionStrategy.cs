using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Strategies;

public class UnconfiguredSessionStrategy(IBotClient botClient) : IUpdateStrategy
{
    public int Priority => 30;

    public bool CanHandle(string text, ChatSession? session) => string.IsNullOrEmpty(session?.TrelloEmail);

    public async Task HandleAsync(long userId, long chatId, string text, ChatSession? session, CancellationToken ct)
    {
        await botClient.SendMessageAsync(chatId, "Please configure your unique Trello board email address first using `/board_email <email>@app.trello.com`.", ct);
    }
}
