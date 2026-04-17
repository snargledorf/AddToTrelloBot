using AddToTrelloInboxBot.Domain.Entities;

namespace AddToTrelloInboxBot.Domain.Interfaces;

public interface IChatSessionRepository
{
    Task<ChatSession?> GetByChatIdAsync(long chatId);
    Task UpsertAsync(ChatSession session);
}
