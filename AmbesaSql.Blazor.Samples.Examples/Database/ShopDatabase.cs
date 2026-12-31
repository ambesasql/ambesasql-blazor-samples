namespace AmbesaSql.Blazor.Samples.Examples.Database;

/// <summary>
/// The database of every sample, Shop, in four steps: the database, the tables with their relations (a customer with its address, an order with its
/// customer and its lines), the indexes, and the data, one INSERT per document. It fits in what the browser allows: one database, Community.
/// </summary>
public static class ShopDatabase
{
    public const string NAME = "Shop";

    public const string DROP = "DROP DATABASE IF EXISTS Shop";

    public static IReadOnlyList<SetupStep> Steps { get; } =
    [
        new SetupStep("Create the database", "The browser keeps one database, in the private storage of this site (OPFS).", "CREATE DATABASE Shop"),
        new SetupStep("Create the tables", "A relation is the type of its column: ITEM REFERENCES holds one record, ARRAY REFERENCES a list, and ON DELETE CASCADE says who owns it.",
            """
            USE Shop
            CREATE TABLE Addresses (
                Id NUMBER:0 AUTO_INCREMENT PRIMARY KEY,
                Street TEXT NOT NULL,
                City TEXT NOT NULL,
                PostalCode TEXT NOT NULL
            )
            CREATE TABLE Customers (
                Id NUMBER:0 AUTO_INCREMENT PRIMARY KEY,
                Name TEXT NOT NULL,
                Email TEXT NOT NULL UNIQUE,
                Address ITEM REFERENCES Addresses ON DELETE CASCADE
            )
            CREATE TABLE Products (
                Id NUMBER:0 AUTO_INCREMENT PRIMARY KEY,
                Sku TEXT NOT NULL UNIQUE,
                Name TEXT NOT NULL,
                Description TEXT NOT NULL DEFAULT '',
                Price NUMBER:2 NOT NULL CHECK (Price >= 0),
                Stock NUMBER:0 NOT NULL DEFAULT 0 CHECK (Stock >= 0)
            )
            CREATE TABLE OrderLines (
                Id NUMBER:0 AUTO_INCREMENT PRIMARY KEY,
                Product ITEM REFERENCES Products NOT NULL,
                Quantity NUMBER:0 NOT NULL CHECK (Quantity > 0),
                Price NUMBER:2 NOT NULL,
                Subtotal NUMBER:2 GENERATED ALWAYS AS (Quantity * Price) STORED
            )
            CREATE TABLE Orders (
                Id NUMBER:0 AUTO_INCREMENT PRIMARY KEY,
                Customer ITEM REFERENCES Customers NOT NULL,
                Status TEXT NOT NULL DEFAULT 'pending' CHECK (Status IN ('pending', 'paid', 'shipped')),
                Lines ARRAY REFERENCES OrderLines ON DELETE CASCADE CHECK (COUNT(Lines.Id) >= 1),
                Total NUMBER:2 GENERATED ALWAYS AS (SUM(Lines.Subtotal)) STORED
            )
            """),
        new SetupStep("Create the indexes", "An index on the name of the customers, and a full-text index on the products, searched with CONTAINS.",
            """
            USE Shop
            CREATE INDEX Customers_Name ON Customers (Name)
            CREATE FULLTEXT INDEX Products_Text ON Products (Name, Description) LANGUAGE en
            """),
        new SetupStep("Add the data", "One INSERT per document: an order arrives with its customer, the address and its lines, and the engine stores each one in its table.",
            """
            USE Shop
            INSERT INTO Products (Sku, Name, Description, Price, Stock) VALUES
                ('COF-1', 'Coffee beans', 'Arabica coffee beans from Colombia, roasted this week', 12.50, 40),
                ('TEA-1', 'Green tea', 'Japanese sencha green tea in loose leaves', 8.90, 25),
                ('MUG-1', 'Ceramic mug', 'A white ceramic mug for coffee or tea', 6.00, 60),
                ('GRN-1', 'Coffee grinder', 'A manual grinder with ceramic burrs for coffee beans', 39.00, 8)
            INSERT INTO Orders {
                "Customer": {"Name": "Ana Pérez", "Email": "ana@example.com", "Address": {"Street": "Calle Mayor 3", "City": "Valencia", "PostalCode": "46001"}},
                "Status": "paid",
                "Lines": [{"Product": 1, "Quantity": 2, "Price": 12.50}, {"Product": 3, "Quantity": 1, "Price": 6.00}]
            }
            INSERT INTO Orders {
                "Customer": {"Name": "Luis Gómez", "Email": "luis@example.com", "Address": {"Street": "Gran Vía 10", "City": "Madrid", "PostalCode": "28013"}},
                "Lines": [{"Product": 2, "Quantity": 3, "Price": 8.90}]
            }
            INSERT INTO Orders {"Customer": 1, "Status": "shipped", "Lines": [{"Product": 4, "Quantity": 1, "Price": 39.00}]}
            """)
    ];
}
