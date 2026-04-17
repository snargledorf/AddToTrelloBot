using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Strategies;

public class SetBoardEmailStrategy(IBotClient botClient, IChatSessionRepository repository) : IUpdateStrategy
{
    public int Priority => 15;

    public bool CanHandle(string text, ChatSession? session) => text.StartsWith("/board_email");

    public async Task HandleAsync(long userId, long chatId, string text, ChatSession? session, CancellationToken ct)
    {
        string email = text.Replace("/board_email", "").Trim();
        if (string.IsNullOrWhiteSpace(email))
        {
            await botClient.SendMessageAsync(chatId, "Usage: `/board_email <your_unique_email>@app.trello.com`", ct);
            return;
        }

        session ??= new ChatSession { UserId = userId };
        session.TrelloEmail = email;
        await repository.UpsertAsync(session);
        await botClient.SendMessageAsync(chatId, $"Trello Board Email configured to: {email}", ct);
    }
}
