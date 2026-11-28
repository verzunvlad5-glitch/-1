using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

public static class Tournament
{
    private class Team
    {
        public string Name = "";
        public int Wins, Draws, Losses;
        public int Played => Wins + Draws + Losses;
        public int Points => Wins * 3 + Draws;
    }

    public static void Tally(Stream inStream, Stream outStream)
    {
        var teams = new Dictionary<string, Team>();

        Team GetTeam(string name)
        {
            if (!teams.TryGetValue(name, out var team))
                teams[name] = team = new Team { Name = name };
            return team;
        }

        using var reader = new StreamReader(inStream);
        string? line;

        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var parts = line.Split(';');
            if (parts.Length != 3)
                throw new FormatException($"Invalid line: {line}");

            var first = GetTeam(parts[0]);
            var second = GetTeam(parts[1]);

            switch (parts[2])
            {
                case "win":
                    first.Wins++;
                    second.Losses++;
                    break;
                case "loss":
                    first.Losses++;
                    second.Wins++;
                    break;
                case "draw":
                    first.Draws++;
                    second.Draws++;
                    break;
                default:
                    throw new FormatException($"Invalid result: {parts[2]}");
            }
        }

        var rows = teams.Values
            .OrderByDescending(t => t.Points)
            .ThenBy(t => t.Name, StringComparer.Ordinal)
            .Select(t => $"{t.Name,-30} | {t.Played,2} | {t.Wins,2} | {t.Draws,2} | {t.Losses,2} | {t.Points,2}");

        var header = "Team                           | MP |  W |  D |  L |  P";
        var table = string.Join("\n", rows.Prepend(header));

        using var writer = new StreamWriter(outStream, new UTF8Encoding(false), 1024, leaveOpen: true);
        writer.Write(table);
    }
}