using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AddToTrelloInboxBot.Infrastructure.Data;

public class EfChatSessionRepository(AppDbContext dbContext) : IChatSessionRepository
{
    public async Task<ChatSession?> GetByUserIdAsync(long userId)
    {
        return await dbContext.ChatSessions.FirstOrDefaultAsync(s => s.UserId == userId);
    }

    public async Task UpsertAsync(ChatSession session)
    {
        var existing = await dbContext.ChatSessions.FirstOrDefaultAsync(s => s.UserId == session.UserId);
        if (existing == null)
        {
            await dbContext.ChatSessions.AddAsync(session);
        }
        else
        {
            existing.TrelloEmail = session.TrelloEmail;
        }
        await dbContext.SaveChangesAsync();
    }
}
