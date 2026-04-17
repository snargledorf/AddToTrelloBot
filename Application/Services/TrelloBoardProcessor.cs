using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Services;

public class TrelloBoardProcessor(
    IChatSessionRepository repository,
    IEnumerable<IUpdateStrategy> strategies,
    ILogger<TrelloBoardProcessor> logger) : ITrelloBoardProcessor
{
    private readonly List<IUpdateStrategy> _strategies = [.. strategies.OrderBy(s => s.Priority)];

    public async Task ProcessUpdateAsync(long userId, long chatId, string text, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(text)) 
            return;

        ChatSession? session = await repository.GetByUserIdAsync(userId);

        if (_strategies.FirstOrDefault(s => s.CanHandle(text, session)) is { } updateStrategy)
            await updateStrategy.HandleAsync(userId, chatId, text, session, ct);
        else
            logger.LogWarning("No strategy found to handle update for user {UserId} in chat {ChatId}", userId, chatId);
    }
}
