using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Services;

public class TrelloInboxProcessor(
    IChatSessionRepository repository,
    IEnumerable<IUpdateStrategy> strategies,
    ILogger<TrelloInboxProcessor> logger) : ITrelloInboxProcessor
{
    private readonly List<IUpdateStrategy> _strategies = [.. strategies.OrderBy(s => s.Priority)];

    public async Task ProcessUpdateAsync(long chatId, string text, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(text)) 
            return;

        ChatSession? session = await repository.GetByChatIdAsync(chatId);

        foreach (IUpdateStrategy strategy in _strategies.Where(strategy => strategy.CanHandle(text, session)))
        {
            await strategy.HandleAsync(chatId, text, session, ct);
            return;
        }

        logger.LogWarning("No strategy found to handle update for chat {ChatId}", chatId);
    }
}
