using System.Data;
using Microsoft.Data.SqlClient;

namespace GCAIMP_UI.Services;

/// <summary>Result of calling a Milestone 2 stored procedure or table-valued function.</summary>
public class ProcResult
{
    public List<Dictionary<string, object?>> Rows { get; init; } = new();

    /// <summary>The ConfirmationMessage column of the first row, if any.</summary>
    public string? Message { get; init; }

    /// <summary>All Milestone 2 procedures report success with a message containing "successfully".</summary>
    public bool Succeeded => Message != null && Message.Contains("successfully", StringComparison.OrdinalIgnoreCase);

    public Dictionary<string, object?>? First => Rows.FirstOrDefault();

    public T? Get<T>(string column)
    {
        if (First is null || !First.TryGetValue(column, out var v) || v is null || v is DBNull) return default;
        return (T)Convert.ChangeType(v, Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T));
    }
}

/// <summary>Calls stored procedures and table functions with ADO.NET and reads every returned row.</summary>
public class ProcedureRunner
{
    private readonly string _connectionString;
    private readonly ILogger<ProcedureRunner> _log;

    private const string GenericDbMessage = "a database error occurred (details are in the server log). Try again; if it keeps failing, contact the site administrator";

    // Every CATCH block in procedures.sql returns 'Error: ' + ERROR_MESSAGE(), which can carry any SQL Server or trigger text.
    // Only these deliberate business messages (the procedures' own validation) may start with "Error:" and be shown as they are.
    private static readonly System.Text.RegularExpressions.Regex EngineError = new(
        @"^Error:(?!\s*(total credit hours must be greater than zero\.|This person is already a Dean of a faculty|this faculty already has a program with this name\.|program name cannot be NULL or blank\.|faculty name cannot be NULL or blank\.|faculty ID cannot be NULL\.|faculty does not exist\.|Dean doesnt exist|a faculty with this name already exists\.)\s*$)",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);

    public ProcedureRunner(IConfiguration config, ILogger<ProcedureRunner> log)
    {
        _log = log;
        _connectionString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is missing.");
    }

    /// <summary>EXEC a stored procedure. Parameters are passed by name, without the @.</summary>
    public Task<ProcResult> ExecAsync(string procedure, object? args = null) =>
        RunAsync(procedure, CommandType.StoredProcedure, args);

    /// <summary>SELECT * FROM a table-valued function, e.g. Select("ViewMemberInfo", new { MemberID = 4 }).</summary>
    public Task<ProcResult> SelectAsync(string function, object? args = null)
    {
        var props = args?.GetType().GetProperties() ?? Array.Empty<System.Reflection.PropertyInfo>();
        string list = string.Join(", ", props.Select(p => "@" + p.Name));
        return RunAsync($"SELECT * FROM {function}({list})", CommandType.Text, args);
    }

    /// <summary>SELECT dbo.fn(@args) AS Value, for scalar functions such as GetPLOAttainment.
    /// The value is in the "Value" column of the only row (null when the function returns NULL).</summary>
    public Task<ProcResult> ScalarAsync(string function, object? args = null)
    {
        var props = args?.GetType().GetProperties() ?? Array.Empty<System.Reflection.PropertyInfo>();
        string list = string.Join(", ", props.Select(p => "@" + p.Name));
        return RunAsync($"SELECT dbo.{function}({list}) AS Value", CommandType.Text, args);
    }

    private async Task<ProcResult> RunAsync(string text, CommandType type, object? args)
    {
        try
        {
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = new SqlCommand(text, conn) { CommandType = type };
            if (args != null)
                foreach (var p in args.GetType().GetProperties())
                    cmd.Parameters.AddWithValue("@" + p.Name, p.GetValue(args) ?? DBNull.Value);

            var rows = new List<Dictionary<string, object?>>();
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] = await reader.IsDBNullAsync(i) ? null : reader.GetValue(i);
                rows.Add(row);
            }

            string? message = rows.Count > 0 && rows[0].TryGetValue("ConfirmationMessage", out var m) ? m?.ToString() : null;
            if (message != null && EngineError.IsMatch(message))
            {
                // A procedure's CATCH block returned SQL Server's own text (table, constraint or column names): log it, show a generic reason.
                _log.LogError("Database call {Command} returned an engine error: {Message}", text, message);
                message = GenericDbMessage;
                foreach (var row in rows) if (row.ContainsKey("ConfirmationMessage")) row["ConfirmationMessage"] = message;
            }
            return new ProcResult { Rows = rows, Message = message };
        }
        catch (SqlException ex)
        {
            // Full details go to the server log only; users never see SQL Server's internal text.
            _log.LogError(ex, "Database call {Command} failed", text);
            return new ProcResult { Message = GenericDbMessage };
        }
    }
}
