// PostToolUse hook: after a file edit, builds the owning .NET project and reports compile errors.
// Run with: dotnet run CompileChecker.cs   (hook JSON arrives on stdin)
// Exit 0 = build OK / not applicable, exit 2 = build failed (stderr is fed back to Claude).

using System.Diagnostics;
using System.Text.Json;

return CompileChecker.Run();

static class CompileChecker
{
    static readonly string[] Extensions = { ".cs", ".cshtml", ".razor", ".csproj" };

    public static int Run()
    {
        using var doc = JsonDocument.Parse(Console.In.ReadToEnd());
        var root = doc.RootElement;

        if (!root.TryGetProperty("tool_input", out var input)) return 0;
        string path = Str(input, "file_path");
        if (path.Length == 0) return 0;

        string cwd = Str(root, "cwd");
        string full = Path.GetFullPath(path, string.IsNullOrEmpty(cwd) ? Directory.GetCurrentDirectory() : cwd);

        if (!Extensions.Contains(Path.GetExtension(full), StringComparer.OrdinalIgnoreCase)) return 0;

        string? proj = FindProject(full);
        if (proj == null) return 0; // file does not belong to a .NET project

        var psi = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (var a in new[] { "build", proj, "--nologo", "-v", "q", "-clp:NoSummary" })
            psi.ArgumentList.Add(a);

        using var p = Process.Start(psi)!;
        string stdout = p.StandardOutput.ReadToEnd();
        string stderr = p.StandardError.ReadToEnd();
        p.WaitForExit();

        if (p.ExitCode != 0)
        {
            var errors = (stdout + "\n" + stderr)
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(l => l.Contains(": error ", StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .Take(25);

            Console.Error.WriteLine($"BUILD FAILED after editing {Path.GetFileName(full)} ({Path.GetFileName(proj)}):");
            Console.Error.WriteLine(string.Join("\n", errors));
            Console.Error.WriteLine("Fix these compile errors.");
            return 2;
        }

        return RunTests(root, cwd);
    }

    // Build passed: run every test project under <project root>/tests (tests/test-cases holds
    // read-only markdown specs, which are not runnable and are skipped here).
    static int RunTests(JsonElement root, string cwd)
    {
        string projectDir = Environment.GetEnvironmentVariable("CLAUDE_PROJECT_DIR") ?? cwd;
        if (string.IsNullOrEmpty(projectDir)) projectDir = Directory.GetCurrentDirectory();
        string testsDir = Path.Combine(projectDir, "tests");
        if (!Directory.Exists(testsDir)) return 0;

        var testProjects = Directory.GetFiles(testsDir, "*.csproj", SearchOption.AllDirectories);
        int result = 0;
        foreach (var tp in testProjects)
        {
            var psi = new ProcessStartInfo("dotnet")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            foreach (var a in new[] { "test", tp, "--nologo", "-v", "q" }) psi.ArgumentList.Add(a);

            using var t = Process.Start(psi)!;
            string o = t.StandardOutput.ReadToEnd();
            string e = t.StandardError.ReadToEnd();
            t.WaitForExit();
            if (t.ExitCode == 0) continue;

            var failures = (o + "\n" + e)
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(l => l.StartsWith("Failed ", StringComparison.OrdinalIgnoreCase) ||
                            l.Contains(": error ", StringComparison.OrdinalIgnoreCase) ||
                            l.StartsWith("Error Message", StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .Take(25);
            Console.Error.WriteLine($"TESTS FAILED in {Path.GetFileName(tp)}:");
            Console.Error.WriteLine(string.Join("\n", failures));
            result = 2;
        }
        if (result == 2) Console.Error.WriteLine("Fix the failing tests (do not edit tests/test-cases, it is read-only).");
        return result;
    }

    // Walk up from the edited file to the nearest .csproj.
    static string? FindProject(string file)
    {
        for (var dir = new DirectoryInfo(Path.GetDirectoryName(file)!); dir != null; dir = dir.Parent)
        {
            var proj = dir.GetFiles("*.csproj").FirstOrDefault();
            if (proj != null) return proj.FullName;
        }
        return null;
    }

    static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : "";
}
