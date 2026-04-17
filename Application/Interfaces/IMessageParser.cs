namespace AddToTrelloInboxBot.Application.Interfaces;

public interface IMessageParser
{
    (string Title, string Description) Parse(string text);
}
