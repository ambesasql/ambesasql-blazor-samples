namespace AmbesaSql.Blazor.Samples.Localization;

public static class SpanishText
{
    public static SampleText Create() => new()
    {
        Pages = SpanishPages.All,
        Steps =
        [
            new("Crear la base de datos", "El navegador guarda una base de datos, en el almacenamiento privado de este sitio (OPFS)."),
            new("Crear las tablas", "Una relación es el tipo de su columna: ITEM REFERENCES guarda un registro, ARRAY REFERENCES una lista, y ON DELETE CASCADE dice de quién es."),
            new("Crear los índices", "Un índice por el nombre de los clientes y uno de texto completo en los productos, en el que se busca con CONTAINS."),
            new("Añadir los datos", "Un INSERT por documento: un pedido llega con su cliente, la dirección y sus líneas, y el motor guarda cada cosa en su tabla.")
        ],
        Samples = "Ejemplos",
        Ways = "Formas de hablar con el motor",
        BlazorAlone = "Solo Blazor",
        Libraries = "Librerías de componentes",
        Language = "Idioma",
        NothingHere = "Aquí no hay nada.",
        RunStep = "Ejecutar el paso {0}",
        DatabaseReady = "La base de datos está lista.",
        EverySampleWorks = "Todos los ejemplos del menú funcionan ya con ella.",
        DeleteDatabase = "Borrar la base de datos y empezar otra vez",
        DatabaseDeleted = "Borrada.",
        LookingForDatabase = "Buscando la base de datos...",
        DatabaseMissing = "La base de datos Shop todavía no existe en este navegador:",
        CreateItFirst = "créala primero",
        TheCode = "El código",
        Console = "Sentencias enviadas al motor",
        Clear = "Vaciar",
        Parameters = "parámetros",
        Products = "Productos",
        Name = "Nombre",
        Price = "Precio",
        Add = "Añadir un producto",
        Added = "Producto {0} añadido.",
        Edit = "Editar",
        Save = "Guardar",
        Saved = "{0}: {1:0.00} guardado.",
        Delete = "Borrar",
        Order = "Pedido",
        Total = "total",
        Lines = "líneas",
        At = "a",
        OrdersOf = "Los pedidos de {0}, con sus líneas",
        CustomersAndOrders = "Los clientes y sus pedidos",
        FilterByName = "Filtrar por nombre",
        ProductsAndPage = "Productos: {0} · Página {1} de {2}",
        Words = "Palabras",
        Search = "Buscar",
        OrderTwoMugs = "Pedir 2 tazas de cerámica",
        GrindersInStock = "Molinillos de café en existencias:",
        Sell = "Vender {0}",
        Sold = "Vendidos {0}: COMMIT.",
        NotSold = "No hay existencias para {0}: ROLLBACK, no cambia nada."
    };
}
