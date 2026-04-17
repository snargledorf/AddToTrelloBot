namespace AddToTrelloInboxBot.Domain.Entities;

public class ChatSession
{
    public long ChatId { get; set; }
    public string? TrelloEmail { get; set; }
}
