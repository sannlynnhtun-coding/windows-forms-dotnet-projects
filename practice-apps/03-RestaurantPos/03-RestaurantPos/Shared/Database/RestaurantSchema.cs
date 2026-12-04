namespace RestaurantPos.Shared.Database;

public static class RestaurantSchema
{
    public static void Ensure(IDbConnection connection)
    {
        #region Apply only the additive restaurant schema

        using var transaction = connection.BeginTransaction();

        connection.Execute(
            """
            CREATE TABLE IF NOT EXISTS RestaurantSchemaVersion (Version INTEGER PRIMARY KEY);
            CREATE TABLE IF NOT EXISTS RestaurantTable (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL UNIQUE);
            CREATE TABLE IF NOT EXISTS RestaurantMenu (
                Id INTEGER PRIMARY KEY, Name TEXT NOT NULL CHECK(length(trim(Name)) BETWEEN 1 AND 100),
                Category TEXT NOT NULL CHECK(length(trim(Category)) BETWEEN 1 AND 100),
                PriceMinor INTEGER NOT NULL CHECK(PriceMinor BETWEEN 1 AND 100000000),
                Available INTEGER NOT NULL CHECK(Available IN (0,1)));
            CREATE TABLE IF NOT EXISTS RestaurantOrder (
                Id INTEGER PRIMARY KEY, TableId INTEGER REFERENCES RestaurantTable(Id),
                Status TEXT NOT NULL CHECK(Status IN ('Open','Paid','Cancelled')),
                OpenedAt TEXT NOT NULL, ClosedAt TEXT);
            CREATE UNIQUE INDEX IF NOT EXISTS RestaurantOpenTable
                ON RestaurantOrder(TableId) WHERE Status='Open' AND TableId IS NOT NULL;
            CREATE TABLE IF NOT EXISTS RestaurantLine (
                Id INTEGER PRIMARY KEY, OrderId INTEGER NOT NULL REFERENCES RestaurantOrder(Id),
                MenuId INTEGER NOT NULL REFERENCES RestaurantMenu(Id), Name TEXT NOT NULL,
                PriceMinor INTEGER NOT NULL CHECK(PriceMinor BETWEEN 1 AND 100000000),
                Quantity INTEGER NOT NULL CHECK(Quantity BETWEEN 1 AND 1000),
                Notes TEXT NOT NULL CHECK(length(Notes)<=200),
                Status TEXT NOT NULL CHECK(Status IN ('Draft','Sent','Preparing','Ready','Served','Voided')));
            CREATE INDEX IF NOT EXISTS RestaurantLinesByOrder ON RestaurantLine(OrderId);
            CREATE INDEX IF NOT EXISTS RestaurantKitchen ON RestaurantLine(Status);
            CREATE TABLE IF NOT EXISTS RestaurantPayment (
                Id TEXT PRIMARY KEY, OrderId INTEGER NOT NULL UNIQUE REFERENCES RestaurantOrder(Id),
                TotalMinor INTEGER NOT NULL CHECK(TotalMinor BETWEEN 1 AND 1000000000000),
                TenderedMinor INTEGER NOT NULL CHECK(TenderedMinor BETWEEN TotalMinor AND 1000000000000),
                ChangeMinor INTEGER NOT NULL CHECK(ChangeMinor=TenderedMinor-TotalMinor), PaidAt TEXT NOT NULL);
            CREATE INDEX IF NOT EXISTS RestaurantPaymentsByDay ON RestaurantPayment(PaidAt);
            CREATE TABLE IF NOT EXISTS RestaurantVoid (
                Id INTEGER PRIMARY KEY, LineId INTEGER NOT NULL UNIQUE REFERENCES RestaurantLine(Id),
                Reason TEXT NOT NULL CHECK(length(trim(Reason)) BETWEEN 1 AND 200),
                OperatorName TEXT NOT NULL, VoidedAt TEXT NOT NULL);
            """,
            transaction: transaction);

        var version = connection.ExecuteScalar<long>(
            "SELECT COALESCE(MAX(Version),0) FROM RestaurantSchemaVersion",
            transaction: transaction);

        if (version > 1)
            throw new InvalidOperationException("This restaurant database requires a newer application.");

        if (version == 0)
        {
            connection.Execute(
                """
                INSERT OR IGNORE INTO RestaurantTable VALUES (1,'Table 1'),(2,'Table 2'),(3,'Table 3'),(4,'Table 4');
                INSERT OR IGNORE INTO RestaurantMenu VALUES
                    (1,'Garden salad','Starters',650,1),(2,'Roast chicken','Mains',1450,1),
                    (3,'Mushroom pasta','Mains',1200,1),(4,'Bistro burger','Mains',1100,1),
                    (5,'Iced tea','Drinks',350,1),(6,'Lemon tart','Desserts',550,1);
                INSERT INTO RestaurantSchemaVersion VALUES(1);
                """,
                transaction: transaction);
        }

        transaction.Commit();

        #endregion
    }
}
