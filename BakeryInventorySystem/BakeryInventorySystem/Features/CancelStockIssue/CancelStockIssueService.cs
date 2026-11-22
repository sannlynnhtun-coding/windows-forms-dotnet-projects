using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.CancelStockIssue;

public sealed class CancelStockIssueService(IDatabaseConnections connections)
{
    public Result<CancelStockIssueResponse> Execute(CancelStockIssueRequest request)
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

            using (var get = Sql.Command(
                connection,
                transaction,
                "SELECT PROCODE,SUM(OUTQTY) FROM tblStockOut WHERE TRANSNUM=@id GROUP BY PROCODE",
                ("@id", request.TransactionId)))
            using (var reader = get.ExecuteReader())
                while (reader.Read())
                    rows.Add((Convert.ToString(reader[0]), Convert.ToInt32(reader[1])));

            if (rows.Count == 0)
                return Result<CancelStockIssueResponse>.NotFoundError("Transaction not found.");

            foreach (var row in rows)
            {
                using var reverse = Sql.Command(
                    connection,
                    transaction,
                    "UPDATE tblProductInfo SET PROQTY=PROQTY+@qty WHERE PROCODE=@code",
                    ("@qty", row.Quantity),
                    ("@code", row.Code));

                if (reverse.ExecuteNonQuery() == 0)
                    return Result<CancelStockIssueResponse>.ValidationError(
                        "Stock cannot be reversed for this transaction.");
            }

            using (var delete = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblStockOut WHERE TRANSNUM=@id",
                ("@id", request.TransactionId)))
                if (delete.ExecuteNonQuery() == 0)
                    return Result<CancelStockIssueResponse>.NotFoundError("Transaction not found.");

            transaction.Commit();

            return Result<CancelStockIssueResponse>.Success(new(), "Transaction cancelled.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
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
