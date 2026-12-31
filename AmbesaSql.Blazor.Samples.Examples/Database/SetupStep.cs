namespace AmbesaSql.Blazor.Samples.Examples.Database;

/// <summary>One step of creating the database of the samples: its title, what it does and its SQL, shown before it runs.</summary>
public sealed record SetupStep(string Title, string Explanation, string Sql);
