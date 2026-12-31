using System.Diagnostics;
using System.Text.Json;

namespace AmbesaSql.Blazor.Samples.Examples.Console;

/// <summary>
/// The console of the samples: every statement the pages send to the engine, with its parameters, the time it took and the rows it gave or changed, the
/// last one first. Only our numbers: nothing is compared with other engines.
/// </summary>
public sealed class StatementLog
{
    public const int KEPT = 200;

    private readonly List<StatementEntry> Entries = [];

    public event Action? Changed;

    public IReadOnlyList<StatementEntry> Latest()
    {
        lock(Entries)
            return Entries.ToList();
    }

    public void Clear()
    {
        lock(Entries)
            Entries.Clear();
        Changed?.Invoke();
    }

    /// <summary>Runs the statement, times it and writes it down with what it gave, or with its error, which it throws again.</summary>
    public async Task<T> RunAsync<T>(string way, string sql, object? parameters, Func<Task<T>> run, Func<T, string> outcome)
    {
        Stopwatch watch = Stopwatch.StartNew();
        T result;
        try
        {
            result = await run();
            Add(new StatementEntry(DateTimeOffset.Now, way, sql, ParametersOf(parameters), watch.Elapsed, outcome(result), false));
        }
        catch(Exception failed)
        {
            Add(new StatementEntry(DateTimeOffset.Now, way, sql, ParametersOf(parameters), watch.Elapsed, failed.Message, true));
            throw;
        }
        return result;
    }

    public static string Rows(int count) => count == 1 ? "1 row" : $"{count} rows";

    private void Add(StatementEntry entry)
    {
        lock(Entries)
        {
            Entries.Insert(0, entry);
            if(Entries.Count > KEPT)
                Entries.RemoveAt(Entries.Count - 1);
        }
        Changed?.Invoke();
    }

    private static string ParametersOf(object? parameters) => parameters is null ? string.Empty : JsonSerializer.Serialize(parameters);
}
