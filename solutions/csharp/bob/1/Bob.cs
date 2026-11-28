using System.Linq;

public static class Bob
{
    public static string Response(string statement)
    {
        if (string.IsNullOrWhiteSpace(statement))
            return "Fine. Be that way!";

        string text = statement.Trim();

        bool isQuestion = text.EndsWith("?");
        bool isShouting = text.Any(char.IsLetter) && !text.Any(char.IsLower);

        return (isShouting, isQuestion) switch
        {
            (true, true) => "Calm down, I know what I'm doing!",
            (true, false) => "Whoa, chill out!",
            (false, true) => "Sure.",
            _ => "Whatever."
        };
    }
}