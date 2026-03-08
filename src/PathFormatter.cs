namespace uclean;

static class PathFormatter
{
    private const int MaxPathDisplayLength = 70;

    /// <summary>
    /// Shortens a given file path by truncating it to a predefined maximum length
    /// while preserving the start and end portions of the path, separated by ellipsis.
    /// </summary>
    public static string Shorten(string path)
    {
        if (path.Length <= MaxPathDisplayLength) return path;

        const int half = (MaxPathDisplayLength - 3) / 2;
        return $"{path[..half]}...{path[^half..]}";
    }
}
