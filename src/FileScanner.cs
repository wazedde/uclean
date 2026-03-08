using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace uclean;

public record struct MatchStat(string Char, int Count);

public class MatchStatistics(MatchStat[] Stats) : IEnumerable<MatchStat>
{
    public IEnumerator<MatchStat> GetEnumerator() => ((IEnumerable<MatchStat>)Stats).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString() => string.Join(", ", Stats.Select(s => $"{s.Char} ({s.Count})"));
}

/// <summary>
/// Scans a file for Unicode characters matching a given regex pattern.
/// </summary>
/// <param name="matchRegex">The regular expression used to match patterns in file content.</param>
/// <param name="summary">The scan summary where statistics are added to.</param>
public class FileScanner(Regex matchRegex, ScanSummary summary)
{
    public void ScanFile(string file)
    {
        try
        {
            string content = File.ReadAllText(file, Encoding.UTF8);
            var matches = matchRegex.Matches(content);
            if (matches.Count == 0) return;

            summary.CountFile();
            var matchStats = GetMatchStatistics(matches);
            summary.RecordOccurrences(matchStats);
            Console.WriteLine($"[FOUND] {PathFormatter.Shorten(file)} (Found: {matchStats})");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WARN] Could not scan file {PathFormatter.Shorten(file)}: {ex.Message}");
        }
    }

    public static MatchStatistics GetMatchStatistics(MatchCollection matches)
    {
        var stats = matches.GroupBy(m => m.Value)
            .Select(g => new MatchStat(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .ToArray();
        return new MatchStatistics(stats);
    }
}
