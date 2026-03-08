using System.Text;
using System.Text.RegularExpressions;

namespace uclean;

/// <summary>
/// Processes a file by replacing Unicode characters with ASCII equivalents.
/// </summary>
/// <param name="config">The configuration settings for the file processing.</param>
/// <param name="replacements">The list of replacement rules to apply.</param>
/// <param name="matchRegex">The regular expression used to match patterns in file content.</param>
/// <param name="summary">The scan summary where statistics are added to.</param>
public class FileProcessor(
    ScannerConfig config,
    List<ReplacementRule> replacements,
    Regex matchRegex,
    ScanSummary summary)
{
    public void ProcessFile(string file)
    {
        try
        {
            string content = File.ReadAllText(file, Encoding.UTF8);
            var matches = matchRegex.Matches(content);
            if (matches.Count == 0) return;

            var matchStats = FileScanner.GetMatchStatistics(matches);

            if (config.ReplaceStatus == ReplaceStatus.Confirmed)
            {
                string originalContent = content;
                content = replacements.Aggregate(content, (current, rule) => rule.Pattern.Replace(current, rule.Replacement));

                if (content == originalContent) return;

                File.WriteAllText(file, content, Encoding.UTF8);
                Console.WriteLine($"[FIXED] {PathFormatter.Shorten(file)} (Found: {matchStats})");
                summary.CountModifiedFile();
            }
            else
            {
                Console.WriteLine($"[FOUND] {PathFormatter.Shorten(file)} (Found: {matchStats})");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WARN] Could not process file {PathFormatter.Shorten(file)}: {ex.Message}");
        }
    }
}
