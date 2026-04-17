using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Strategies;

public class ConfigureEmailStrategy(
    IBotClient botClient, 
    IChatSessionRepository repository) : IUpdateStrategy
{
    public int Priority => 20;

    public bool CanHandle(string text, ChatSession? session) => 
        text.Contains("@") && text.Contains("trello.com");

    public async Task HandleAsync(long chatId, string text, ChatSession? session, CancellationToken ct)
    {
        session ??= new ChatSession { ChatId = chatId };
        session.TrelloEmail = text.Trim();
        await repository.UpsertAsync(session);
        await botClient.SendMessageAsync(chatId, $"Trello Inbox email configured to: {session.TrelloEmail}", ct);
    }
}
