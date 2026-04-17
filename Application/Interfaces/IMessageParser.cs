namespace AddToTrelloBot.Application.Interfaces;

public interface IMessageParser
{
    (string Title, string Description) Parse(string text);
}

