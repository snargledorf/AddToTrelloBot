using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Strategies;

public class UnconfiguredSessionStrategy(IBotClient botClient) : IUpdateStrategy
{
    public int Priority => 30;

    public bool CanHandle(string text, ChatSession? session) => session?.TrelloEmail == null;

    public async Task HandleAsync(long chatId, string text, ChatSession? session, CancellationToken ct)
    {
        await botClient.SendMessageAsync(chatId, "Please configure your Trello Inbox email address first by sending it to me.", ct);
    }
}
