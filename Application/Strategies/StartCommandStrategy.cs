using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Domain.Entities;
using AddToTrelloInboxBot.Domain.Interfaces;

namespace AddToTrelloInboxBot.Application.Strategies;

public class StartCommandStrategy(IBotClient botClient) : IUpdateStrategy
{
    public int Priority => 10;

    public bool CanHandle(string text, ChatSession? session) => text.StartsWith("/start");

    public async Task HandleAsync(long userId, long chatId, string text, ChatSession? session, CancellationToken ct)
    {
        var welcomeMessage = """
            Welcome! I can help you add cards to your Trello boards.

            To get started, you need to provide your unique Trello board email address.
            You can find this in your Trello board settings under 'Email-to-board settings'.

            Command: `/board_email <your_unique_email>@app.trello.com`

            Once configured, any message you send me will be added as a card to that Trello board.
            """;
        await botClient.SendMessageAsync(chatId, welcomeMessage, ct);
    }
}
