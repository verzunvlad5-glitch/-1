using System;
using System.Linq;

public static class Acronym
{
    public static string Abbreviate(string phrase)
    {
        var letters = phrase
            .Split(new[] { ' ', '-', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => word.FirstOrDefault(char.IsLetter))
            .Where(letter => letter != default(char))
            .Select(char.ToUpperInvariant)
            .ToArray();

        return new string(letters);
    }
}