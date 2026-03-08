using static uclean.ConfigFlags;

namespace uclean;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            Run(args);
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Error: Permission denied to access one or more directories.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
        }
    }

    private static void Run(string[] args)
    {
        var config = ScannerConfig.Parse(args);
        if (config == null) return;

        var ruleRegistry = new RuleRegistry(config.HasFlag(AllowLatin1));

        if (config.HasFlag(ListRules))
        {
            ruleRegistry.PrintRules();
            return;
        }

        var masterRegex = ruleRegistry.BuildRegex();
        var summary = new ScanSummary();

        Console.WriteLine($"Scanning files in {config.TargetDirectory}...");
        Console.WriteLine($"Extensions: {string.Join(", ", config.Extensions)}");
        if (config.HasFlag(AllowLatin1))
        {
            Console.WriteLine("Mode: Allowing Latin-1 Supplement (128-255) characters.");
        }

        Console.WriteLine(config.HasFlag(Replace) ? "Mode: REPLACE (Files will be modified)\n" : "Mode: SCAN ONLY (Use --replace to modify files)\n");

        var files = CollectTargetFiles(config.TargetDirectory, config.HasFlag(ScanRecursive), config.Extensions);

        var scanner = new FileScanner(masterRegex, summary);
        foreach (string file in files)
            scanner.ScanFile(file);

        if (config.ReplaceStatus == ReplaceStatus.Unconfirmed && summary.FileCount > 0)
        {
            Console.WriteLine($"\nWARNING: You are about to modify {summary.FileCount} file(s).");
            Console.Write("Do you want to continue? (y/N): ");
            string? response = Console.ReadLine();
            if (response?.Trim().ToLower() == "y")
            {
                config.SetFlag(ForceReplacement);
            }
        }

        var processor = new FileProcessor(config, ruleRegistry.Replacements, masterRegex, summary);
        switch (config.ReplaceStatus)
        {
            // Replacement confirmed
            case ReplaceStatus.Confirmed when summary.FileCount > 0:
                {
                    Console.WriteLine();
                    foreach (string file in files)
                    {
                        processor.ProcessFile(file);
                    }
                    break;
                }
            // Replacement not confirmed
            case ReplaceStatus.Unconfirmed:
                Console.WriteLine("Operation cancelled. No files were modified.");
                break;
        }

        summary.PrintSummary(config.HasFlag(ShowCount));
    }

    private static List<string> CollectTargetFiles(string targetDirectory, bool searchRecursively, HashSet<string> extensionsSet)
    {
        string[] excludedDirectories =
        [
            "bin",
            "obj",
            ".git",
            ".idea",
            ".vs",
            "node_modules",
            "vendor",
            "dist",
            "build",
            "out",
            "target",
            ".gradle",
            ".venv",
            "venv",
            "__pycache__",
            ".pytest_cache",
            ".mypy_cache",
            ".tox",
            "coverage",
            "TestResults",
            "artifacts"
        ];
        var searchOption = searchRecursively ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        return Directory.EnumerateFiles(targetDirectory, "*.*", searchOption)
            .Where(file => extensionsSet.Contains(Path.GetExtension(file)) &&
                !file.Split(Path.DirectorySeparatorChar).Intersect(excludedDirectories).Any())
            .ToList();
    }
}
