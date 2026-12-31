namespace AmbesaSql.Blazor.Samples.Localization;

/// <summary>The address of each page, without its language: in Spanish it goes after /es.</summary>
public static class SamplePaths
{
    public const string HOME = "/";
    public const string ENGINE = "/ways/engine";
    public const string ADO_NET = "/ways/adonet";
    public const string DAPPER = "/ways/dapper";
    public const string QUICK_GRID = "/blazor/quickgrid";
    public const string MASTER_DETAIL = "/blazor/master-detail";
    public const string SEARCH = "/blazor/search";
    public const string RETURNING = "/blazor/returning";
    public const string TRANSACTION = "/blazor/transaction";
    public const string MUD_BLAZOR = "/libraries/mudblazor";
    public const string RADZEN = "/libraries/radzen";
    public const string ANT_DESIGN = "/libraries/antdesign";

    public static IReadOnlyList<string> Ways { get; } = [ENGINE, ADO_NET, DAPPER];

    public static IReadOnlyList<string> BlazorAlone { get; } = [QUICK_GRID, MASTER_DETAIL, SEARCH, RETURNING, TRANSACTION];

    public static IReadOnlyList<string> Libraries { get; } = [MUD_BLAZOR, RADZEN, ANT_DESIGN];

    public static IReadOnlyList<string> All { get; } = [HOME, .. Ways, .. BlazorAlone, .. Libraries];
}
