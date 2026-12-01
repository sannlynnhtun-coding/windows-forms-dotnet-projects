using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Stock.StockReceipts;

public sealed class StockReceiptsCancelStockReceiptService(IDatabaseConnections connections)
{
    public Result<CancelStockReceiptResponse> CancelStockReceipt(CancelStockReceiptRequest request)
    {
        #region Validate input

        if (request.TransactionId.IsNullOrEmpty())
            return Result<CancelStockReceiptResponse>.ValidationError("Complete all required fields.");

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
                "SELECT PROCODE,SUM(RECEIVEDQTY) FROM tblStockIn WHERE TRANSNUM=@id GROUP BY PROCODE",
                ("@id", request.TransactionId))))
                while (reader.Read())
                    rows.Add((Convert.ToString(reader[0]), Convert.ToInt32(reader[1])));

            if (rows.Count == 0)
                return Result<CancelStockReceiptResponse>.NotFoundError("Transaction not found.");

            foreach (var row in rows)
            {
                var reverse = connection.Sql(
                    transaction,
                    "UPDATE tblProductInfo SET PROQTY=PROQTY-@qty WHERE PROCODE=@code AND PROQTY>=@qty",
                    ("@qty", row.Quantity),
                    ("@code", row.Code));

                if (connection.Execute(reverse) == 0)
                    return Result<CancelStockReceiptResponse>.ValidationError(
                        "Stock cannot be reversed for this transaction.");
            }

            if (connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM tblStockIn WHERE TRANSNUM=@id",
                ("@id", request.TransactionId))) == 0)
                return Result<CancelStockReceiptResponse>.NotFoundError("Transaction not found.");

            transaction.Commit();

            return Result<CancelStockReceiptResponse>.Success(new(), "Transaction cancelled.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<CancelStockReceiptResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CancelStockReceiptResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
