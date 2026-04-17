namespace AddToTrelloInboxBot.Domain.Entities;

public record BotChatMessage(long UserId, long ChatId, string Text);
