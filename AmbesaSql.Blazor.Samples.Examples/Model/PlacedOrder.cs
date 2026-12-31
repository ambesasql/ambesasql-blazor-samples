namespace AmbesaSql.Blazor.Samples.Examples.Model;

/// <summary>What RETURNING gives of a new order: its key, the total the engine generated and the keys of the lines it created.</summary>
public sealed class PlacedOrder
{
    public long Id { get; set; }

    public decimal Total { get; set; }

    public List<long> LineIds { get; set; } = [];
}
