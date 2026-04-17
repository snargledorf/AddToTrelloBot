using AddToTrelloInboxBot.Domain.Entities;

namespace AddToTrelloInboxBot.Application.Interfaces;

public interface IUpdateStrategy
{
    int Priority { get; }
    bool CanHandle(string text, ChatSession? session);
    Task HandleAsync(long userId, long chatId, string text, ChatSession? session, CancellationToken ct);
}
