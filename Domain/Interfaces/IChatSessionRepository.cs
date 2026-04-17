using AddToTrelloBot.Domain.Entities;

namespace AddToTrelloBot.Domain.Interfaces;

public interface IChatSessionRepository
{
    Task<ChatSession?> GetByUserIdAsync(long userId);
    Task UpsertAsync(ChatSession session);
}

