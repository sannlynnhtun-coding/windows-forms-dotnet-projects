namespace CafeBilling.Shared.Database;

internal static class CafeSchema
{
    internal static void Ensure(IDbConnection connection)
    {
        #region Install the additive café schema and seed the catalog once

        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "CREATE TABLE IF NOT EXISTS CafeSchemaVersion (Version INTEGER PRIMARY KEY)",
            transaction: transaction);

        var version = connection.ExecuteScalar<long>(
            "SELECT COALESCE(MAX(Version),0) FROM CafeSchemaVersion",
            transaction: transaction);

        if (version == 0)
            Install(connection, transaction);
        else if (version != 1)
            throw new InvalidOperationException("The café database requires a newer application.");

        transaction.Commit();

        #endregion
    }

    private static void Install(IDbConnection connection, IDbTransaction transaction)
    {
        #region Create version one tables and demo menu variants

        connection.Execute(
            """
            CREATE TABLE CafeVariant (
                Id INTEGER PRIMARY KEY, Product TEXT NOT NULL, Category TEXT NOT NULL,
                Size TEXT NOT NULL, PriceMinor INTEGER NOT NULL CHECK(PriceMinor BETWEEN 1 AND 100000000),
                Available INTEGER NOT NULL CHECK(Available IN (0,1)), UNIQUE(Product, Size));
            CREATE TABLE CafeSale (
                Id TEXT PRIMARY KEY NOT NULL, PayloadHash TEXT NOT NULL,
                TotalMinor INTEGER NOT NULL CHECK(TotalMinor > 0),
                TenderedMinor INTEGER NOT NULL CHECK(TenderedMinor >= TotalMinor),
                PaidUtc TEXT NOT NULL);
            CREATE INDEX CafeSalesByTime ON CafeSale(PaidUtc);
            CREATE TABLE CafeSaleLine (
                SaleId TEXT NOT NULL REFERENCES CafeSale(Id), VariantId INTEGER NOT NULL REFERENCES CafeVariant(Id),
                Product TEXT NOT NULL, Size TEXT NOT NULL, PriceMinor INTEGER NOT NULL CHECK(PriceMinor > 0),
                Quantity INTEGER NOT NULL CHECK(Quantity BETWEEN 1 AND 1000), PRIMARY KEY(SaleId, VariantId));
            CREATE TABLE CafeDayClose (
                Day TEXT PRIMARY KEY NOT NULL, ExpectedMinor INTEGER NOT NULL CHECK(ExpectedMinor >= 0),
                CountedMinor INTEGER NOT NULL CHECK(CountedMinor >= 0),
                DifferenceMinor INTEGER NOT NULL CHECK(DifferenceMinor = CountedMinor - ExpectedMinor),
                Operator TEXT NOT NULL, ClosedUtc TEXT NOT NULL);
            INSERT INTO CafeVariant VALUES
                (1,'Latte','Coffee','Small',350,1),(2,'Latte','Coffee','Medium',450,1),(3,'Latte','Coffee','Large',550,1),
                (4,'Americano','Coffee','Small',250,1),(5,'Americano','Coffee','Medium',350,1),(6,'Americano','Coffee','Large',450,1),
                (7,'Mocha','Coffee','Small',450,1),(8,'Mocha','Coffee','Medium',550,1),(9,'Mocha','Coffee','Large',650,1),
                (10,'Iced tea','Tea','Small',250,1),(11,'Iced tea','Tea','Medium',350,1),(12,'Iced tea','Tea','Large',450,1),
                (13,'Croissant','Snacks','Regular',250,1),(14,'Banana bread','Snacks','Regular',300,1);
            INSERT INTO CafeSchemaVersion VALUES(1);
            """,
            transaction: transaction);

        #endregion
    }
}
