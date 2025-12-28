namespace Zap.Core.Tools;

using System.Text;
using System.Text.RegularExpressions;

public static class FileTools
{
    public static IReadOnlyList<string> ListFiles(
        string root,
        string searchPattern = "*",
        bool recursive = true
    )
    {
        var option = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

        return Directory
            .EnumerateFiles(root, searchPattern, option)
            .Select(path => Path.GetRelativePath(root, path))
            .ToList();
    }

    public static string FileTree(string root, int maxDepth = 5)
    {
        var sb = new StringBuilder();
        BuildTreeInternal(root, sb, "", 0, maxDepth);
        return sb.ToString();
    }

    private static void BuildTreeInternal(
        string path,
        StringBuilder sb,
        string indent,
        int depth,
        int maxDepth
    )
    {
        if (depth > maxDepth)
            return;

        foreach (var dir in Directory.GetDirectories(path))
        {
            sb.AppendLine($"{indent}📁 {Path.GetFileName(dir)}");
            BuildTreeInternal(dir, sb, indent + "  ", depth + 1, maxDepth);
        }

        foreach (var file in Directory.GetFiles(path))
        {
            sb.AppendLine($"{indent}📄 {Path.GetFileName(file)}");
        }
    }

    public static string ReadFile(string root, string relativePath, int maxChars = 20_000)
    {
        var fullPath = Path.GetFullPath(Path.Combine(root, relativePath));

        if (!fullPath.StartsWith(Path.GetFullPath(root)))
            throw new InvalidOperationException("Path escapes repository root");

        var content = File.ReadAllText(fullPath);

        if (content.Length > maxChars)
            return content[..maxChars] + "\n\n// truncated";

        return content;
    }

    public static IReadOnlyList<SearchResult> SearchText(
        string root,
        string pattern,
        string filePattern = "*.cs"
    )
    {
        var regex = new Regex(pattern, RegexOptions.Compiled);
        var results = new List<SearchResult>();

        foreach (
            var file in Directory.EnumerateFiles(root, filePattern, SearchOption.AllDirectories)
        )
        {
            var lines = File.ReadAllLines(file);

            for (int i = 0; i < lines.Length; i++)
            {
                if (regex.IsMatch(lines[i]))
                {
                    results.Add(
                        new SearchResult(Path.GetRelativePath(root, file), i + 1, lines[i].Trim())
                    );
                }
            }
        }

        return results;
    }
}

public record SearchResult(string File, int Line, string Text);
