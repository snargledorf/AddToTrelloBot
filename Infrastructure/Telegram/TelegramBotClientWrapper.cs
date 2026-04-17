using System.Threading.Channels;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace AddToTrelloInboxBot.Infrastructure.Telegram;

public class TelegramBotClientWrapper(
    IOptions<BotSettings> settings,
    ILogger<TelegramBotClientWrapper> logger) : IBotClient, IBotUpdateReader, IUpdateHandler
{
    private readonly ITelegramBotClient _botClient = new TelegramBotClient(settings.Value.Token);
    private readonly Channel<BotChatMessage> _channel = Channel.CreateUnbounded<BotChatMessage>();

    public async Task SendMessageAsync(long chatId, string text, CancellationToken cancellationToken = default)
    {
        await _botClient.SendMessage(chatId, text, cancellationToken: cancellationToken);
    }

    public async IAsyncEnumerable<BotChatMessage> ReadUpdatesAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
    {
        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = [UpdateType.Message]
        };
        
        _botClient.StartReceiving(this, receiverOptions, cancellationToken: ct);
        
        logger.LogInformation("Telegram Bot started. Waiting for updates...");
        await foreach (BotChatMessage update in _channel.Reader.ReadAllAsync(ct))
            yield return update;
    }

    public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        if (update.Message is { Text: { } text, From: { } from })
            await _channel.Writer.WriteAsync(new BotChatMessage(from.Id, update.Message.Chat.Id, text), cancellationToken);
    }

    public async Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Telegram Bot polling error");
        
        // Cooldown in case of network connection error
        if (exception is RequestException)
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
    }
}
