namespace WarehouseControl.Shared.Database;

internal static class DocklineSchema
{
    internal static void Ensure(SqliteConnection connection)
    {
        #region Add the warehouse ledger alongside the practice tables

        using var transaction = WarehouseControlDatabase.BeginWarehouseWrite(connection);

        connection.Execute(
            TursoDb.CreateCommand(
            transaction,
            """
            CREATE TABLE IF NOT EXISTS DocklineProduct (
                Sku TEXT PRIMARY KEY, Name TEXT NOT NULL, Threshold INTEGER NOT NULL CHECK (Threshold BETWEEN 0 AND 1000000),
                Active INTEGER NOT NULL CHECK (Active IN (0,1))
            );
            CREATE TABLE IF NOT EXISTS DocklineLocation (
                Code TEXT PRIMARY KEY, Name TEXT NOT NULL, Active INTEGER NOT NULL CHECK (Active IN (0,1))
            );
            CREATE TABLE IF NOT EXISTS DocklineBalance (
                Sku TEXT NOT NULL REFERENCES DocklineProduct(Sku), Bin TEXT NOT NULL REFERENCES DocklineLocation(Code),
                Quantity INTEGER NOT NULL CHECK (Quantity >= 0), Revision INTEGER NOT NULL CHECK (Revision > 0),
                PRIMARY KEY (Sku,Bin)
            );
            CREATE TABLE IF NOT EXISTS DocklineMovement (
                Id INTEGER PRIMARY KEY, OperationKey TEXT NOT NULL UNIQUE, Fingerprint TEXT NOT NULL,
                Kind TEXT NOT NULL CHECK (Kind IN ('Receipt','Transfer','Issue','Count')),
                Sku TEXT NOT NULL REFERENCES DocklineProduct(Sku), Product TEXT NOT NULL, Quantity INTEGER NOT NULL,
                Reference TEXT NOT NULL, Reason TEXT NOT NULL, Operator TEXT NOT NULL, PostedUtc TEXT NOT NULL, Day TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS DocklineChange (
                MovementId INTEGER NOT NULL REFERENCES DocklineMovement(Id), Position INTEGER NOT NULL,
                Bin TEXT NOT NULL REFERENCES DocklineLocation(Code),
                BeforeQuantity INTEGER NOT NULL CHECK (BeforeQuantity >= 0),
                AfterQuantity INTEGER NOT NULL CHECK (AfterQuantity >= 0),
                PRIMARY KEY (MovementId, Position)
            );
            CREATE INDEX IF NOT EXISTS DocklineBalancesByBin ON DocklineBalance(Bin);
            CREATE INDEX IF NOT EXISTS DocklineMovementsByKind ON DocklineMovement(Kind,Id);
            CREATE TABLE IF NOT EXISTS DocklineSeed (Version INTEGER PRIMARY KEY);
            CREATE TABLE IF NOT EXISTS AppSettings (Key TEXT PRIMARY KEY, Value TEXT NOT NULL);
            """,
            []));

        var seeded = connection.ExecuteScalar<long>(
            TursoDb.CreateCommand(transaction, "SELECT COUNT(*) FROM DocklineSeed WHERE Version=1", []));

        if (seeded == 0)
        {
            connection.Execute(
                TursoDb.CreateCommand(
                transaction,
                """
                INSERT INTO DocklineProduct VALUES
                    ('SEAL-48','Packing Tape',12,1), ('WRAP-50','Stretch Wrap',12,1),
                    ('LABEL-100','Shipping Labels',10,1), ('TOTE-32','Stackable Tote',8,1),
                    ('GLOVE-M','Handling Gloves',8,1);
                INSERT INTO DocklineLocation VALUES
                    ('A-01','Aisle A · Rack 01',1), ('B-04','Aisle B · Rack 04',1),
                    ('C-02','Aisle C · Rack 02',1), ('RCV-01','Receiving dock',1);
                INSERT INTO DocklineBalance VALUES
                    ('SEAL-48','A-01',12,1), ('SEAL-48','B-04',8,1),
                    ('WRAP-50','A-01',14,1), ('WRAP-50','B-04',32,1),
                    ('LABEL-100','A-01',7,1), ('TOTE-32','C-02',18,1), ('GLOVE-M','B-04',22,1);
                INSERT INTO DocklineSeed VALUES (1);
                """,
                []));
        }

        transaction.Commit();

        #endregion
    }
}
