namespace uclean;

public class ScanSummary
{
    private readonly Dictionary<string, int> _globalStats = new();

    /// <summary>
    /// The number of files scanned.
    /// </summary>
    public int FileCount { get; private set; }

    /// <summary>
    /// The number of files modified during the scan.
    /// </summary>
    public int ModifiedFileCount { get; private set; }

    /// <summary>
    /// Increments the file count.
    /// </summary>
    public void CountFile() => FileCount++;

    /// <summary>
    /// Increments the modified file count.
    /// </summary>
    public void CountModifiedFile() => ModifiedFileCount++;

    /// <summary>
    /// Records an occurrence of a single character.
    /// </summary>
    public void RecordOccurrence(MatchStat character)
    {
        _globalStats.TryAdd(character.Char, 0);
        _globalStats[character.Char] += character.Count;
    }

    /// <summary>
    /// Records occurrences of multiple characters.
    /// </summary>
    public void RecordOccurrences(IEnumerable<MatchStat> stats)
    {
        foreach (var matchStat in stats)
        {
            RecordOccurrence(matchStat);
        }
    }

    public void PrintSummary(bool showOccurrences)
    {
        Console.WriteLine($"\nScan complete. Found {FileCount} file(s) containing target Unicode characters.");

        if (_globalStats.Count != 0 && showOccurrences)
        {
            Console.WriteLine("\nSummary of found characters:");
            foreach (var stat in _globalStats.OrderByDescending(kvp => kvp.Value))
            {
                Console.WriteLine($"- {stat.Key} : {stat.Value} occurrences");
            }
        }

        if (ModifiedFileCount > 0)
        {
            Console.WriteLine($"\nSuccessfully modified {ModifiedFileCount} file(s).");
        }
    }
}
