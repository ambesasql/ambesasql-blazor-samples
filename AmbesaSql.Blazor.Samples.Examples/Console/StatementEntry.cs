namespace AmbesaSql.Blazor.Samples.Examples.Console;

/// <summary>One statement sent to the engine, as the console shows it: when, by which way, its SQL and parameters, how long it took and what it gave.</summary>
public sealed record StatementEntry(DateTimeOffset At, string Way, string Sql, string Parameters, TimeSpan Elapsed, string Outcome, bool Failed);
