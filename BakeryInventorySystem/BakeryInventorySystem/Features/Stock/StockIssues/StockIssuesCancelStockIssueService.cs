using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Stock.StockIssues;

public sealed class StockIssuesCancelStockIssueService(IDatabaseConnections connections)
{
    public Result<CancelStockIssueResponse> CancelStockIssue(CancelStockIssueRequest request)
    {
        #region Validate input

        if (request.TransactionId.IsNullOrEmpty())
            return Result<CancelStockIssueResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();
            var rows = new System.Collections.Generic.List<(string Code, int Quantity)>();

            using (var reader = connection.ExecuteReader(
                connection.Sql(
                transaction,
                "SELECT PROCODE,SUM(OUTQTY) FROM tblStockOut WHERE TRANSNUM=@id GROUP BY PROCODE",
                ("@id", request.TransactionId))))
                while (reader.Read())
                    rows.Add((Convert.ToString(reader[0]), Convert.ToInt32(reader[1])));

            if (rows.Count == 0)
                return Result<CancelStockIssueResponse>.NotFoundError("Transaction not found.");

            foreach (var row in rows)
            {
                var reverse = connection.Sql(
                    transaction,
                    "UPDATE tblProductInfo SET PROQTY=PROQTY+@qty WHERE PROCODE=@code",
                    ("@qty", row.Quantity),
                    ("@code", row.Code));

                if (connection.Execute(reverse) == 0)
                    return Result<CancelStockIssueResponse>.ValidationError(
                        "Stock cannot be reversed for this transaction.");
            }

            if (connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM tblStockOut WHERE TRANSNUM=@id",
                ("@id", request.TransactionId))) == 0)
                return Result<CancelStockIssueResponse>.NotFoundError("Transaction not found.");

            transaction.Commit();

            return Result<CancelStockIssueResponse>.Success(new(), "Transaction cancelled.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<CancelStockIssueResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CancelStockIssueResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
