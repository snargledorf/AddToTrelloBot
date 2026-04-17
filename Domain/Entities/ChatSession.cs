namespace AddToTrelloInboxBot.Domain.Entities;

public class ChatSession
{
    public long UserId { get; set; }
    public string? TrelloEmail { get; set; }
}
