using AmbesaSql.Blazor.Samples.Examples.Database;
using AmbesaSql.Entities.Interfaces.SQL;
using AmbesaSql.Entities.Sql;

namespace AmbesaSql.Blazor.Samples.Shared;

/// <summary>Whether the database of the samples exists in this browser, which every page but the first one needs; it is asked again after the first page changes it.</summary>
public sealed class ShopState(ISqlExecutor sql)
{
    private bool? Known;

    public async Task<bool> ExistsAsync()
    {
        if(Known is null)
        {
            IReadOnlyList<SqlStatementResult> used = await sql.ExecuteAsync("USE " + ShopDatabase.NAME);
            Known = used.All(result => result.Succeeded);
        }
        return Known.Value;
    }

    public void Forget() => Known = null;
}
