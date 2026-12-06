namespace ElectronicsStock.Shared.Database;

internal static class TechHubSchema
{
    internal static void Ensure(SqliteConnection connection, DateTimeOffset now)
    {
        #region Add the native store tables and initialize fresh stock once

        using var transaction = connection.BeginTransaction();

        connection.Execute(
            TursoDb.CreateCommand(
                transaction,
                """
                CREATE TABLE IF NOT EXISTS TechHubProduct (
                    Sku TEXT PRIMARY KEY, Name TEXT NOT NULL, Brand TEXT NOT NULL, Model TEXT NOT NULL,
                    Category TEXT NOT NULL, Tracking TEXT NOT NULL CHECK (Tracking IN ('None','IMEI','Serial')),
                    PriceMinor INTEGER NOT NULL CHECK (PriceMinor >= 0), WarrantyMonths INTEGER NOT NULL,
                    Active INTEGER NOT NULL CHECK (Active IN (0,1)), BulkStock INTEGER NOT NULL CHECK (BulkStock >= 0)
                );
                CREATE TABLE IF NOT EXISTS TechHubSale (
                    Id INTEGER PRIMARY KEY, Attempt TEXT NOT NULL UNIQUE, Fingerprint TEXT NOT NULL, Operator TEXT NOT NULL,
                    PaidUtc TEXT NOT NULL, Day TEXT NOT NULL, TotalMinor INTEGER NOT NULL, CashMinor INTEGER NOT NULL,
                    ChangeMinor INTEGER NOT NULL
                );
                CREATE TABLE IF NOT EXISTS TechHubUnit (
                    Tracking TEXT NOT NULL, Identifier TEXT NOT NULL, Sku TEXT NOT NULL REFERENCES TechHubProduct(Sku),
                    SaleId INTEGER REFERENCES TechHubSale(Id), PRIMARY KEY (Tracking, Identifier)
                );
                CREATE TABLE IF NOT EXISTS TechHubSaleLine (
                    SaleId INTEGER NOT NULL REFERENCES TechHubSale(Id), Position INTEGER NOT NULL,
                    Sku TEXT NOT NULL REFERENCES TechHubProduct(Sku), Name TEXT NOT NULL, PriceMinor INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL, Tracking TEXT NOT NULL, Identifier TEXT, WarrantyMonths INTEGER NOT NULL,
                    WarrantyStart TEXT, WarrantyExpiry TEXT, PRIMARY KEY (SaleId, Position)
                );
                CREATE TABLE IF NOT EXISTS TechHubMovement (
                    Id INTEGER PRIMARY KEY, Sku TEXT NOT NULL REFERENCES TechHubProduct(Sku), Tracking TEXT NOT NULL,
                    Identifier TEXT, Quantity INTEGER NOT NULL, Operator TEXT NOT NULL, OccurredUtc TEXT NOT NULL,
                    Day TEXT NOT NULL, SaleId INTEGER REFERENCES TechHubSale(Id), Event TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS TechHubUnitStock ON TechHubUnit(Sku, SaleId);
                CREATE INDEX IF NOT EXISTS TechHubMovementUnit ON TechHubMovement(Tracking, Identifier, Id);
                CREATE INDEX IF NOT EXISTS TechHubSaleDay ON TechHubSale(Day, Id);
                CREATE INDEX IF NOT EXISTS TechHubLineSku ON TechHubSaleLine(Sku);
                CREATE TABLE IF NOT EXISTS AppSettings (Key TEXT PRIMARY KEY, Value TEXT NOT NULL);
                CREATE TABLE IF NOT EXISTS TechHubSeed (Version INTEGER PRIMARY KEY);
                """,
                []));

        var seeded = connection.ExecuteScalar<int>(
            TursoDb.CreateCommand(transaction, "SELECT COUNT(*) FROM TechHubSeed WHERE Version=1", []));

        if (seeded == 0)
        {
            connection.Execute(
                TursoDb.CreateCommand(
                transaction,
                """
                INSERT INTO TechHubProduct VALUES
                    ('PX1','Pulse X1','Pulse','X1','Phones','IMEI',34900,12,1,0),
                    ('ECH-20','Echo Wireless','Echo','E20','Audio','Serial',8900,12,1,0),
                    ('NOVA-14','NovaBook 14','Nova','N14','Computers','Serial',74900,24,1,0),
                    ('CBL-60','USB-C Cable','TechHub','60W','Accessories','None',1200,0,1,16),
                    ('GAN-45','45W Wall Charger','TechHub','GaN45','Accessories','None',2800,0,1,9);
                INSERT INTO TechHubUnit (Tracking, Identifier, Sku) VALUES
                    ('IMEI','000000000000011','PX1'),('IMEI','000000000000012','PX1'),
                    ('Serial','DEMO-E20-01','ECH-20'),('Serial','DEMO-E20-02','ECH-20'),('Serial','DEMO-E20-03','ECH-20'),
                    ('Serial','DEMO-N14-01','NOVA-14'),('Serial','DEMO-N14-02','NOVA-14');
                INSERT INTO TechHubMovement (Sku,Tracking,Identifier,Quantity,Operator,OccurredUtc,Day,Event)
                    SELECT Sku,Tracking,Identifier,1,'Opening stock',@utc,@day,'Opening stock' FROM TechHubUnit;
                INSERT INTO TechHubMovement (Sku,Tracking,Quantity,Operator,OccurredUtc,Day,Event)
                    SELECT Sku,Tracking,BulkStock,'Opening stock',@utc,@day,'Opening stock'
                    FROM TechHubProduct WHERE BulkStock>0;
                INSERT INTO TechHubSeed VALUES (1);
                """,
                [("utc", StoreDay.Timestamp(now)), ("day", StoreDay.Key(StoreDay.From(now)))]));
        }

        transaction.Commit();

        #endregion
    }
}
