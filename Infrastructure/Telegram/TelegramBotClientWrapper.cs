using System.Threading.Channels;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;

namespace AddToTrelloInboxBot.Infrastructure.Telegram;

public class TelegramBotClientWrapper(
    IOptions<BotSettings> settings,
    ILogger<TelegramBotClientWrapper> logger) : IBotClient, IBotUpdateReader
{
    private readonly ITelegramBotClient _botClient = new TelegramBotClient(settings.Value.Token);

    public async Task SendMessageAsync(long chatId, string text, CancellationToken cancellationToken = default)
    {
        await _botClient.SendMessage(chatId, text, cancellationToken: cancellationToken);
    }

    public async IAsyncEnumerable<BotUpdate> ReadUpdatesAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
    {
        var channel = Channel.CreateUnbounded<BotUpdate>();

        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = Array.Empty<UpdateType>()
        };

        _botClient.StartReceiving(
            updateHandler: async (client, update, token) => 
            {
                if (update.Message is { Text: { } text })
                {
                    await channel.Writer.WriteAsync(new BotUpdate(update.Message.Chat.Id, text), token);
                }
            },
            errorHandler: (client, ex, token) => 
            {
                logger.LogError(ex, "Telegram Bot polling error");
                return Task.CompletedTask;
            },
            receiverOptions: receiverOptions,
            cancellationToken: ct
        );

        logger.LogInformation("Telegram Bot started. Waiting for updates...");

        await foreach (var update in channel.Reader.ReadAllAsync(ct))
        {
            yield return update;
        }
    }
}
