using AddToTrelloInboxBot.Application.Interfaces;

namespace AddToTrelloInboxBot.Application.Services;

public class MessageParser : IMessageParser
{
    public (string Title, string Description) Parse(string text)
    {
        using var reader = new StringReader(text);

        string? title = reader.ReadLine();
        if (string.IsNullOrEmpty(title))
            return (string.Empty, string.Empty);

        SkipWhiteSpaceBetweenTitleAndDescription();

        return (title, reader.ReadToEnd());

        void SkipWhiteSpaceBetweenTitleAndDescription()
        {
            int nextChar;
            while ((nextChar = reader.Peek()) != -1 && char.IsWhiteSpace((char)nextChar))
                reader.Read();
        }
    }
}
