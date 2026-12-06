namespace BakeryShop.Shared.Database;

internal static class BakerySchema
{
    internal static void Ensure(IDbConnection connection)
    {
        #region Install once without importing old sample stock

        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "CREATE TABLE IF NOT EXISTS BakerySchemaVersion (Version INTEGER PRIMARY KEY)",
            transaction: transaction);

        var version = connection.ExecuteScalar<long>(
            "SELECT COALESCE(MAX(Version),0) FROM BakerySchemaVersion",
            transaction: transaction);

        if (version == 0)
        {
            var legacy = connection.ExecuteScalar<long>(
                "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND LOWER(name) IN ('practiceitem','practiceoperation','appsettings')",
                transaction: transaction) > 0;

            Install(connection, transaction, legacy);
        }
        else if (version != 1)
        {
            throw new InvalidOperationException("The bakery database requires a newer application.");
        }

        transaction.Commit();

        #endregion
    }

    private static void Install(IDbConnection connection, IDbTransaction transaction, bool legacy)
    {
        #region Create bakery-specific tables and the base ingredient list

        connection.Execute(
            """
            CREATE TABLE IF NOT EXISTS AppSettings (Key TEXT PRIMARY KEY, Value TEXT NOT NULL);
            CREATE TABLE BakeryProduct (
                Id INTEGER PRIMARY KEY, Name TEXT NOT NULL COLLATE NOCASE UNIQUE,
                Category TEXT NOT NULL CHECK(Category IN ('Bread','Pastry','Cake')),
                PriceMinor INTEGER NOT NULL CHECK(PriceMinor BETWEEN 1 AND 100000000),
                ShelfLife TEXT NOT NULL, Stock INTEGER NOT NULL CHECK(Stock BETWEEN 0 AND 1000000000),
                Active INTEGER NOT NULL CHECK(Active IN (0,1)));
            CREATE TABLE BakeryIngredient (
                Id INTEGER PRIMARY KEY, Name TEXT NOT NULL UNIQUE, Unit TEXT NOT NULL CHECK(Unit IN ('g','mL')),
                Stock INTEGER NOT NULL CHECK(Stock BETWEEN 0 AND 1000000000), LowStock INTEGER NOT NULL);
            CREATE TABLE BakeryMovement (
                Id TEXT NOT NULL PRIMARY KEY, RequestHash TEXT NOT NULL,
                Kind TEXT NOT NULL CHECK(Kind IN ('Production','Waste','Ingredient used','Ingredient received')),
                ProductId INTEGER REFERENCES BakeryProduct(Id), IngredientId INTEGER REFERENCES BakeryIngredient(Id),
                Item TEXT NOT NULL, Unit TEXT NOT NULL, Delta INTEGER NOT NULL CHECK(Delta <> 0),
                BalanceAfter INTEGER NOT NULL CHECK(BalanceAfter BETWEEN 0 AND 1000000000),
                Note TEXT NOT NULL, Operator TEXT NOT NULL, Day TEXT NOT NULL, RecordedUtc TEXT NOT NULL,
                CHECK(
                    (Kind='Production' AND ProductId IS NOT NULL AND IngredientId IS NULL AND Delta>0)
                    OR (Kind='Waste' AND ProductId IS NOT NULL AND IngredientId IS NULL AND Delta<0)
                    OR (Kind='Ingredient used' AND IngredientId IS NOT NULL AND ProductId IS NULL AND Delta<0)
                    OR (Kind='Ingredient received' AND IngredientId IS NOT NULL AND ProductId IS NULL AND Delta>0)
                ));
            CREATE INDEX BakeryMovementTime ON BakeryMovement(RecordedUtc);
            CREATE TABLE BakerySale (
                Id TEXT NOT NULL PRIMARY KEY, RequestHash TEXT NOT NULL, Day TEXT NOT NULL,
                TotalMinor INTEGER NOT NULL CHECK(TotalMinor>0), TenderedMinor INTEGER NOT NULL CHECK(TenderedMinor>=TotalMinor),
                Operator TEXT NOT NULL, PaidUtc TEXT NOT NULL);
            CREATE INDEX BakerySaleTime ON BakerySale(PaidUtc);
            CREATE TABLE BakerySaleLine (
                SaleId TEXT NOT NULL REFERENCES BakerySale(Id), ProductId INTEGER NOT NULL REFERENCES BakeryProduct(Id),
                Item TEXT NOT NULL, PriceMinor INTEGER NOT NULL CHECK(PriceMinor>0),
                Quantity INTEGER NOT NULL CHECK(Quantity BETWEEN 1 AND 1000),
                PRIMARY KEY (SaleId,ProductId));
            CREATE TABLE BakeryDayClose (
                Day TEXT NOT NULL PRIMARY KEY, ExpectedMinor INTEGER NOT NULL CHECK(ExpectedMinor>=0),
                CountedMinor INTEGER NOT NULL CHECK(CountedMinor>=0), DifferenceMinor INTEGER NOT NULL
                CHECK(DifferenceMinor=CountedMinor-ExpectedMinor), Operator TEXT NOT NULL, ClosedUtc TEXT NOT NULL);
            INSERT INTO BakeryIngredient VALUES (1,'Bread flour','g',0,2000),(2,'Butter','g',0,800),(3,'Whole milk','mL',0,1000);
            INSERT INTO BakerySchemaVersion VALUES(1);
            """,
            transaction: transaction);

        if (!legacy)
            SeedDemo(connection, transaction);

        #endregion
    }

    private static void SeedDemo(IDbConnection connection, IDbTransaction transaction)
    {
        #region Seed new practice databases with opening demo stock only

        connection.Execute(
            """
            INSERT INTO BakeryProduct VALUES
                (1,'Sourdough loaf','Bread',550,'Best within 3 days',8,1),
                (2,'Butter croissant','Pastry',325,'Best the same day',12,1),
                (3,'Milk bread','Bread',425,'Best within 2 days',6,1),
                (4,'Cinnamon bun','Pastry',375,'Best the same day',3,1),
                (5,'Lemon tea cake','Cake',625,'Best within 3 days',5,1),
                (6,'Chocolate tart','Cake',575,'Keep chilled',0,1);
            UPDATE BakeryIngredient SET Stock=CASE Id WHEN 1 THEN 8000 WHEN 2 THEN 3500 ELSE 4200 END;
            """,
            transaction: transaction);

        #endregion
    }
}
