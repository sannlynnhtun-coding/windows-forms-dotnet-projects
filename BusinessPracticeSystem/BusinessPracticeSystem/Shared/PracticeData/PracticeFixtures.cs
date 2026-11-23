using BusinessPracticeSystem.Shared.Database;
using Microsoft.Data.Sqlite;
using Shared;
using System.Security.Cryptography;
using System.Text;

namespace BusinessPracticeSystem.Shared.PracticeData;

public sealed class PracticeFixtures(PracticeDatabase database, PracticeSchema schema)
{
    #region Fixed sample identities

    public const string ProductA = "00000000-0000-0000-0000-000000000001";

    public const string ProductB = "00000000-0000-0000-0000-000000000002";

    public static string BranchIdentity(string workspace) => new Guid(
        SHA256.HashData(
        Encoding.UTF8.GetBytes(
        "practice/" + workspace))[..16])
        .ToString();

    #endregion

    public Result<PracticeWorkspace> Create(int fixtureVersion = 1, CancellationToken cancellationToken = default)
    {
        #region Create a new marked workspace without overwriting anything

        if (fixtureVersion != 1)
            return Result<PracticeWorkspace>.InvalidDataError("Only fixture version 1 is supported.");

        var created = schema.Create(cancellationToken);

        if (created.IsError)
            return Result<PracticeWorkspace>.FromError(created);

        #endregion

        #region Seed synthetic records in one transaction

        try
        {
            using var connection = database.Open();
            using var transaction = connection.BeginTransaction();

            for (var title = 1; title <= 20; title++)
                connection.Apply(
                    transaction,
                    "INSERT INTO Scope VALUES(@scope,@title,'practice','USD','UTC')",
                    ("@scope", database.Context.Scope(title)),
                    ("@title", title));

            var scope = database.Context.Scope(1);

            SeedProduct(connection, transaction, scope, ProductA, "A", "Sample product A", "unit", 25000, 10000);

            SeedProduct(connection, transaction, scope, ProductB, "B", "Sample product B", "unit", 30000, 5000);

            connection.Apply(
                transaction,
                "INSERT INTO ProductIdentifier VALUES(@s,'Barcode','000123',@p)",
                ("@s", scope),
                ("@p", ProductA));

            SeedProduct(
                connection,
                transaction,
                database.Context.Scope(10),
                ProductA,
                "BAR",
                "Fictional metal bar",
                "m",
                25000,
                10000);

            SeedProduct(
                connection,
                transaction,
                database.Context.Scope(10),
                ProductB,
                "BOLT",
                "Fictional bolt",
                "piece",
                30000,
                5000);

            var bookstore = database.Context.Scope(12);

            SeedProduct(connection, transaction, bookstore, ProductA, "BOOK-A", "Fictional Atlas", "copy", 25000, 5000);

            SeedProduct(
                connection,
                transaction,
                bookstore,
                ProductB,
                "BOOK-B",
                "Fictional Stories",
                "copy",
                30000,
                4000);

            connection.Apply(
                transaction,
                "INSERT INTO BookMetadata VALUES(@s,@p,NULL,'Fictional Atlas','Ada Example',NULL)",
                ("@s", bookstore),
                ("@p", ProductA));

            connection.Apply(
                transaction,
                "INSERT INTO BookMetadata VALUES(@s,@p,'PRACTICE-002','Fictional Stories','Bo Example','Example Press')",
                ("@s", bookstore),
                ("@p", ProductB));

            var stationery = database.Context.Scope(14);

            SeedProduct(
                connection,
                transaction,
                stationery,
                ProductA,
                "PENCIL",
                "Fictional pencils",
                "piece",
                10000,
                5000);

            SeedProduct(connection, transaction, stationery, ProductB, "RULER", "Fictional ruler", "piece", 20000, 8000);

            cancellationToken.ThrowIfCancellationRequested();

            database.Checkpoint?.Invoke("BeforeSeedCommit");

            transaction.Commit();

            return Result<PracticeWorkspace>.Success(
                new(database.Context.Workspace, database.Paths.DirectoryPath, 1, 8),
                "Synthetic practice workspace created.");
        }
        catch (OperationCanceledException)
        {
            return Result<PracticeWorkspace>.BadRequestError(
                "Sample creation cancelled. Use confirmed Reset for this newly created workspace.");
        }
        catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException)
        {
            return Result<PracticeWorkspace>.SystemError(
                "Sample creation failed. Existing workspaces were not overwritten; reset this new practice workspace or use a new name.");
        }

        #endregion
    }

    private static void SeedProduct(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string scope,
        string id,
        string sku,
        string name,
        string unit,
        long price,
        long quantity)
    {
        #region Seed a deterministic catalog and opening balance

        connection.Apply(
            transaction,
            "INSERT INTO Product(ScopeId,ProductId,Sku,Name,Unit,UnitPriceScaled,Category,Active,Revision) VALUES(@s,@p,@sku,@name,@unit,@price,'Samples',1,1)",
            ("@s", scope),
            ("@p", id),
            ("@sku", sku),
            ("@name", name),
            ("@unit", unit),
            ("@price", price));

        connection.Apply(
            transaction,
            "INSERT INTO StockBalance(ScopeId,ProductId,QuantityScaled) VALUES(@s,@p,@q)",
            ("@s", scope),
            ("@p", id),
            ("@q", quantity));

        #endregion
    }
}
