namespace AmbesaSql.Blazor.Samples.Localization;

public static class SpanishPages
{
    public static IReadOnlyDictionary<string, SamplePageText> All { get; } = new Dictionary<string, SamplePageText>
    {
        [SamplePaths.HOME] = new("1. Crear la base de datos", "Crear la base de datos",
            "AmbesaSQL® funciona aquí, dentro de tu navegador: la base de datos está en el almacenamiento privado de este sitio, y nada sale de él. En el navegador el motor es siempre "
            + "Community sin licencia: una base de datos, 60 tablas, sin cifrado. Ejecuta cada paso y mira la consola de abajo."),
        [SamplePaths.ENGINE] = new("El motor", "El motor directamente",
            "<code>ISqlExecutor</code>, la API del motor registrado con <code>AddAmbesaSql</code>: un guion con sus parámetros, y las filas en JSON con las relaciones anidadas."),
        [SamplePaths.ADO_NET] = new("ADO.NET", "ADO.NET",
            "<code>AmbesaSql.Data</code> con <code>AmbesaSql.Data.Embedded</code> sobre el mismo motor: <code>AddAmbesaSqlDataSource</code>, comandos, parámetros y un lector, "
            + "solo con los métodos <code>Async</code>, los únicos que el navegador puede esperar."),
        [SamplePaths.DAPPER] = new("Dapper", "Dapper",
            "<code>AmbesaSql.Dapper</code> sobre la misma conexión: <code>QueryAsync</code>, <code>ExecuteAsync</code> y <code>QueryNestedAsync</code> para las filas con sus relaciones "
            + "anidadas. Solo los métodos <code>Async</code>."),
        [SamplePaths.QUICK_GRID] = new("QuickGrid", "QuickGrid",
            "La tabla de Microsoft con los productos que da el motor: orden, un filtro por nombre y páginas, todo en el navegador."),
        [SamplePaths.MASTER_DETAIL] = new("Maestro y detalle", "Maestro y detalle",
            "Los clientes, cada uno con su dirección anidada, y los pedidos del que elijas, cada uno con sus líneas y sus productos: dos <code>SELECT</code>, ningún <code>JOIN</code>."),
        [SamplePaths.SEARCH] = new("Búsqueda de texto completo", "Búsqueda de texto completo",
            "El índice de texto completo del nombre y la descripción de los productos: se busca con <code>CONTAINS</code> y se ordena con <code>CONTAINS_RANK</code>. "
            + "Los datos están en inglés: prueba <em>coffee</em>, <em>tea</em> o <em>ceramic -mug</em>."),
        [SamplePaths.RETURNING] = new("RETURNING", "RETURNING",
            "Un pedido de Luis Gómez: el <code>INSERT</code> crea el pedido y su línea, y <code>RETURNING</code> devuelve lo que ha generado el motor, la clave, el total y las claves "
            + "de las líneas."),
        [SamplePaths.TRANSACTION] = new("Transacciones", "Transacciones",
            "Una venta son dos escrituras, las existencias y el pedido, entre <code>BEGIN</code> y <code>COMMIT</code>. Cuando no hay existencias suficientes, falla su <code>CHECK</code> "
            + "y <code>ROLLBACK</code> lo deja todo como estaba."),
        [SamplePaths.MUD_BLAZOR] = new("MudBlazor", "MudBlazor",
            "<code>MudDataGrid</code> con los productos del motor: orden, filtros, páginas y el precio, que se edita en su celda; y los clientes con sus pedidos, cada pedido con sus líneas."),
        [SamplePaths.RADZEN] = new("Radzen", "Radzen",
            "<code>RadzenDataGrid</code> con los productos del motor: orden, filtros, páginas y el precio, que se edita en su fila; y los clientes con sus pedidos, cada pedido con sus líneas."),
        [SamplePaths.ANT_DESIGN] = new("Ant Design", "Ant Design",
            "La <code>Table</code> de Ant Design con los productos del motor: orden, un filtro, páginas y el precio, que se edita en su fila; y los clientes con sus pedidos, cada pedido "
            + "con sus líneas.")
    };
}
