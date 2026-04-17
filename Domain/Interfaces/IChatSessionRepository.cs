using AddToTrelloInboxBot.Domain.Entities;

namespace AddToTrelloInboxBot.Domain.Interfaces;

public interface IChatSessionRepository
{
    Task<ChatSession?> GetByUserIdAsync(long userId);
    Task UpsertAsync(ChatSession session);
}
