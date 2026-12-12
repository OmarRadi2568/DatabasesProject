// PreToolUse hook: blocks any modification inside read-only ("protected") folders.
// Run with: dotnet run ProtectedFolders.cs   (hook JSON arrives on stdin)
// Exit 0 = allow, exit 2 = block (stderr is shown to Claude).

using System.Text.Json;
using System.Text.RegularExpressions;

return ProtectedFolders.Run();

static class ProtectedFolders
{
    // Folders (relative to the project root) that may only be read.
    static readonly string[] Protected = {"DatabasesProject", "tests/test-cases", "tests/security" };

    // Exceptions: protected folder -> subagent types (agent frontmatter name) that may write there.
    static readonly Dictionary<string, string[]> Writers = new()
    {
        ["tests/test-cases"] = new[] { "test-case-writer" },
        ["tests/security"] = new[] { "security-tester" },
    };

    static readonly string[] FileTools = { "Edit", "Write", "MultiEdit", "NotebookEdit" };
    static readonly string[] ShellTools = { "Bash", "PowerShell" };

    // Shell patterns that write, move, delete or redirect output.
    static readonly Regex WriteLike = new(
        @"(>|\b(rm|rmdir|del|erase|mv|move|ren|rename|cp|copy|touch|tee|truncate|mkdir|sed\s+-i|" +
        @"Set-Content|Add-Content|Out-File|Clear-Content|Remove-Item|Move-Item|Copy-Item|Rename-Item|New-Item|" +
        @"git\s+(checkout|restore|reset|clean|rm|mv|apply|stash))\b)",
        RegexOptions.IgnoreCase);

    public static int Run()
    {
        using var doc = JsonDocument.Parse(Console.In.ReadToEnd());
        var root = doc.RootElement;

        string tool = Str(root, "tool_name");
        if (!root.TryGetProperty("tool_input", out var input)) return 0;

        string projectDir = Environment.GetEnvironmentVariable("CLAUDE_PROJECT_DIR")
                            ?? Str(root, "cwd");
        if (string.IsNullOrEmpty(projectDir)) projectDir = Directory.GetCurrentDirectory();
        projectDir = Path.GetFullPath(projectDir);

        // Subagents allowed to write into a protected folder (only that folder).
        string agentType = root.TryGetProperty("agent_id", out _) ? Str(root, "agent_type") : "";
        var protectedNow = Protected
            .Where(p => !(Writers.TryGetValue(p, out var who) && who.Contains(agentType, StringComparer.Ordinal)))
            .ToArray();

        var roots = protectedNow.Select(p => Path.GetFullPath(Path.Combine(projectDir, p))).ToArray();

        if (FileTools.Contains(tool))
        {
            string path = Str(input, "file_path");
            if (path.Length == 0) path = Str(input, "notebook_path");
            if (path.Length > 0 && IsInside(Path.GetFullPath(path, projectDir), roots))
                return Block(path);
        }
        else if (ShellTools.Contains(tool))
        {
            string cmd = Str(input, "command").Replace('\\', '/');
            if (WriteLike.IsMatch(cmd) &&
                protectedNow.Any(p => cmd.Contains(p, StringComparison.OrdinalIgnoreCase)))
                return Block(cmd);
        }
        return 0;
    }

    static bool IsInside(string path, string[] roots) =>
        roots.Any(r => path.Equals(r, StringComparison.OrdinalIgnoreCase) ||
                       path.StartsWith(r + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));

    static int Block(string target)
    {
        Console.Error.WriteLine(
            $"BLOCKED by ProtectedFolders: [{string.Join(", ", Protected)}] is read-only. " +
            $"Reading is allowed, but modifying '{target}' is not. Ask the user to change it manually.");
        return 2;
    }

    static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : "";
}
