using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AddToTrelloInboxBot.Infrastructure.Data;

public class EfChatSessionRepository(AppDbContext context) : IChatSessionRepository
{
    public async Task<ChatSession?> GetByChatIdAsync(long chatId)
    {
        return await context.ChatSessions.FirstOrDefaultAsync(s => s.ChatId == chatId);
    }

    public async Task UpsertAsync(ChatSession session)
    {
        ChatSession? existing = await context.ChatSessions.FirstOrDefaultAsync(s => s.ChatId == session.ChatId);
        if (existing == null)
        {
            context.ChatSessions.Add(session);
        }
        else
        {
            existing.TrelloEmail = session.TrelloEmail;
        }
        await context.SaveChangesAsync();
    }
}
