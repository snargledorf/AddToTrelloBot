using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Strategies;

public class StartCommandStrategy(IBotClient botClient) : IUpdateStrategy
{
    public int Priority => 10;

    public bool CanHandle(string text, ChatSession? session) => text.StartsWith("/start");

    public async Task HandleAsync(long chatId, string text, ChatSession? session, CancellationToken ct)
    {
        await botClient.SendMessageAsync(chatId, "Welcome! Please send your Trello Inbox email address first to configure this chat.", ct);
    }
}
