namespace AmbesaSql.Blazor.Samples.Examples.Model;

/// <summary>An address, which belongs to its customer (ITEM REFERENCES Addresses ON DELETE CASCADE).</summary>
public sealed class Address
{
    public long Id { get; set; }

    public string Street { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string PostalCode { get; set; } = string.Empty;
}
