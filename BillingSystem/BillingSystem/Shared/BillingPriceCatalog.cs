using System;
using System.IO;
using System.Linq;
using global::Shared;

namespace BillingSystem.Shared;

public sealed class BillingPriceCatalog(string filePath, string remoteUrl, string authToken)
{
    public decimal[] LoadPrices()
    {
        #region Open the billing database

        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = remoteUrl ?? filePath,
            Pooling = false
        };

        if (remoteUrl is null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath)));
        }
        else
        {
            if (authToken.IsNullOrEmpty())
                throw new InvalidOperationException("The billing Turso authentication token is missing.");

            connectionString["Auth Token"] = authToken;
        }

        using var connection = TursoDatabase.TursoDb.CreateConnection(connectionString.ConnectionString);

        connection.Open();

        #endregion

        #region Initialize and read prices in one transaction

        using var transaction = connection.BeginTransaction();

        connection.Execute(
            """
            CREATE TABLE IF NOT EXISTS BillingPrice (
                ItemIndex INTEGER PRIMARY KEY CHECK (ItemIndex BETWEEN 0 AND 15),
                PriceCents INTEGER NOT NULL CHECK (PriceCents >= 0)
            )
            """,
            transaction: transaction);

        connection.Execute(
            """
            INSERT INTO BillingPrice (ItemIndex, PriceCents) VALUES
                (0, 120), (1, 129), (2, 129), (3, 145),
                (4, 170), (5, 150), (6, 145), (7, 110),
                (8, 130), (9, 120), (10, 130), (11, 190),
                (12, 150), (13, 140), (14, 130), (15, 110)
            ON CONFLICT (ItemIndex) DO NOTHING
            """,
            transaction: transaction);

        var prices = connection
            .Query<long>(
            "SELECT PriceCents FROM BillingPrice ORDER BY ItemIndex",
            transaction: transaction)
            .Select(cents => cents / 100m)
            .ToArray();

        if (prices.Length != 16)
            throw new InvalidOperationException("The billing price catalog must contain all sixteen items.");

        transaction.Commit();

        return prices;

        #endregion
    }
}
