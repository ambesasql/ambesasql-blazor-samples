namespace AmbesaSql.Blazor.Samples.Examples.Model;

/// <summary>A customer of the shop, with its address nested.</summary>
public sealed class Customer
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public Address? Address { get; set; }
}
