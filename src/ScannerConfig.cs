namespace uclean;

[Flags]
public enum ConfigFlags
{
    None = 0,
    Replace = 1 << 0,
    ForceReplacement = 1 << 1,
    AllowLatin1 = 1 << 2,
    ScanRecursive = 1 << 3,
    ListRules = 1 << 4,
    ShowCount = 1 << 5,
}

public enum ReplaceStatus
{
    /// <summary>
    /// Indicates that no replacement operation will be performed.
    /// </summary>
    NoReplacement,
    /// <summary>
    /// Indicates that the replacement operation is confirmed and will be applied.
    /// </summary>
    Confirmed,
    /// <summary>
    /// Indicates that a replacement is pending confirmation.
    /// </summary>
    Unconfirmed,
}

public class ScannerConfig
{
    public readonly string TargetDirectory;
    public readonly HashSet<string> Extensions;
    private ConfigFlags _flags;

    private ScannerConfig(string targetDirectory, ConfigFlags flags, IEnumerable<string> extensions)
    {
        _flags = flags;
        TargetDirectory = targetDirectory;
        Extensions = new HashSet<string>(extensions, StringComparer.OrdinalIgnoreCase);
    }

    private static readonly string[] DefaultExtensions = [".cs", ".txt", ".md", ".sh", ".py", ".js", ".ts", ".html", ".css", ".sql", ".java", ".rs", ".go", ".cpp", ".h"];

    /// <summary>
    /// Checks if a specific flag is set in the configuration.
    /// </summary>
    public bool HasFlag(ConfigFlags flag) => (_flags & flag) == flag;

    /// <summary>
    /// Sets a flag in the configuration.
    /// </summary>
    public void SetFlag(ConfigFlags force) => _flags |= force;

    /// <summary>
    /// Returns the replacement status based on the configuration flags.
    /// </summary>
    public ReplaceStatus ReplaceStatus
    {
        get
        {
            if (HasFlag(ConfigFlags.Replace))
                return HasFlag(ConfigFlags.ForceReplacement) ? ReplaceStatus.Confirmed : ReplaceStatus.Unconfirmed;

            return ReplaceStatus.NoReplacement;
        }
    }

    /// <summary>
    /// Parses command-line arguments into a configuration object.
    /// </summary>
    public static ScannerConfig? Parse(string[] args)
    {
        if (args.Length == 0 || args.Contains("--help") || args.Contains("-h"))
        {
            ShowUsage();
            return null;
        }

        string? targetDirectory = null;
        string[] extensions = DefaultExtensions;
        var unknownArgs = new List<string>();

        var flags = ConfigFlags.None;

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];

            switch (arg)
            {
                case "--replace":
                    flags |= ConfigFlags.Replace;
                    break;
                case "--force":
                case "-y":
                    flags |= ConfigFlags.ForceReplacement;
                    break;
                case "--allow-latin1":
                    flags |= ConfigFlags.AllowLatin1;
                    break;
                case "--recursive":
                case "-r":
                    flags |= ConfigFlags.ScanRecursive;
                    break;
                case "--list-rules":
                    flags |= ConfigFlags.ListRules;
                    break;
                case "--count":
                    flags |= ConfigFlags.ShowCount;
                    break;
                default:
                    {
                        if (arg.StartsWith("--extensions="))
                        {
                            string val = arg["--extensions=".Length..];
                            string[] parsedExtensions = val.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                            extensions = NormalizeExtensions(parsedExtensions);
                            if (extensions.Length == 0)
                            {
                                Console.WriteLine("Error: --extensions= requires a comma-separated list of extensions.");
                                return null;
                            }
                        }
                        else if (arg == "--extensions")
                        {
                            bool hasNextValue = i + 1 < args.Length && !args[i + 1].StartsWith('-');
                            if (hasNextValue)
                            {
                                string val = args[++i];
                                string[] parsedExtensions = val.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                                extensions = NormalizeExtensions(parsedExtensions);
                                if (extensions.Length == 0)
                                {
                                    Console.WriteLine("Error: --extensions requires a comma-separated list of extensions.");
                                    return null;
                                }
                            }
                            else
                            {
                                Console.WriteLine("Error: --extensions requires a comma-separated list of extensions.");
                                return null;
                            }
                        }
                        else if (!arg.StartsWith("--"))
                        {
                            if (targetDirectory == null)
                            {
                                targetDirectory = arg;
                            }
                            else
                            {
                                unknownArgs.Add(arg);
                            }
                        }
                        else
                        {
                            unknownArgs.Add(arg);
                        }
                        break;
                    }
            }
        }

        if (flags.HasFlag(ConfigFlags.ListRules))
        {
            return new ScannerConfig(targetDirectory ?? ".", flags, extensions);
        }

        if (unknownArgs.Count > 0)
        {
            foreach (string arg in unknownArgs)
            {
                Console.WriteLine($"Error: Unknown or unexpected argument '{arg}'.");
            }
            Console.WriteLine();
            ShowUsage();
            return null;
        }

        if (string.IsNullOrEmpty(targetDirectory))
        {
            Console.WriteLine("Error: No target directory provided.");
            Console.WriteLine();
            ShowUsage();
            return null;
        }

        if (!Directory.Exists(targetDirectory))
        {
            Console.WriteLine($"Error: The directory '{targetDirectory}' does not exist.");
            return null;
        }

        return new ScannerConfig(targetDirectory, flags, extensions);
    }

    private static string[] NormalizeExtensions(string[] exts) =>
        exts.Select(e => e.StartsWith('.') ? e : $".{e}").ToArray();

    private static void ShowUsage()
    {
        Console.WriteLine("Usage: uclean <directory_path> [options]");
        Console.WriteLine("\nOptions:");
        Console.WriteLine("  --replace                 Automatically replace found Unicode characters with ASCII equivalents.");
        Console.WriteLine("                            (WARNING: This is a destructive operation that modifies files.)");
        Console.WriteLine("  --force, -y               Bypass confirmation prompt when using --replace.");
        Console.WriteLine("  --allow-latin1            Allow common symbols in the 128-255 range (e.g., ©, ±, «, ») to stay.");
        Console.WriteLine("  --recursive, -r           Scan directories recursively.");
        Console.WriteLine("  --extensions <ext1,ext2>  Comma-separated list of file extensions to scan.");
        Console.WriteLine($"                            Default: {string.Join(", ", DefaultExtensions)}");
        Console.WriteLine("  --list-rules              Show the list of Unicode characters and their replacements.");
        Console.WriteLine("  --count                   Show the number of occurrences of each character.");
        Console.WriteLine("  --help, -h                Show this help message.");
        Console.WriteLine("\nExample:");
        Console.WriteLine("  uclean ./src --replace --extensions .cs,.txt -r");
    }

}
