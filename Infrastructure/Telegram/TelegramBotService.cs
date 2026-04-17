using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace AddToTrelloInboxBot.Infrastructure.Telegram;

public class TelegramBotService : IBotService
{
    private readonly ITelegramBotClient _botClient;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TelegramBotService> _logger;

    public TelegramBotService(
        IOptions<BotSettings> settings,
        IServiceScopeFactory scopeFactory,
        ILogger<TelegramBotService> logger)
    {
        _botClient = new TelegramBotClient(settings.Value.Token);
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task StartReceivingAsync(CancellationToken cancellationToken)
    {
        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = Array.Empty<UpdateType>() // Receive all update types
        };

        _botClient.StartReceiving(
            updateHandler: HandleUpdateAsync,
            errorHandler: HandlePollingErrorAsync,
            receiverOptions: receiverOptions,
            cancellationToken: cancellationToken
        );

        _logger.LogInformation("Telegram Bot started.");
        await Task.CompletedTask;
    }

    public async Task SendMessageAsync(long chatId, string text)
    {
        await _botClient.SendMessage(chatId, text);
    }

    private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        if (update.Message is not { } message) return;
        if (message.Text is not { } messageText) return;

        var chatId = message.Chat.Id;
        _logger.LogInformation("Received message from {ChatId}: {Text}", chatId, messageText);

        using (var scope = _scopeFactory.CreateScope())
        {
            var trelloService = scope.ServiceProvider.GetRequiredService<ITrelloInboxService>();
            await trelloService.HandleMessageAsync(chatId, messageText);
        }
    }

    private Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Telegram Bot polling error");
        return Task.CompletedTask;
    }
}
