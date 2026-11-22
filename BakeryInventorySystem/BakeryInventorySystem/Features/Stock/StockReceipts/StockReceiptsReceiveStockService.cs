using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Stock.StockReceipts;

public sealed class StockReceiptsReceiveStockService(IDatabaseConnections connections)
{
    public Result<ReceiveStockResponse> ReceiveStock(ReceiveStockRequest request)
    {
        #region Validate input

        if (request.Code.IsNullOrEmpty())
            return Result<ReceiveStockResponse>.ValidationError("Complete all required fields.");

        if (!int.TryParse(request.Quantity, out var quantity) || quantity <= 0)
            return Result<ReceiveStockResponse>.ValidationError("Enter a positive whole quantity.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            using (var reserve = connection.CreateSqlCommand(
                transaction,
                "UPDATE tblAutoNumber SET INCNUM=INCNUM+1 WHERE ID=1"))
                if (reserve.ExecuteNonQuery() == 0)
                    return Result<ReceiveStockResponse>.NotFoundError("Stock sequence missing.");

            string number;

            using (var sequence = connection.CreateSqlCommand(
                transaction,
                "SELECT (STARTNUM & CStr(INCNUM-1)) FROM tblAutoNumber WHERE ID=1"))
                number = Convert.ToString(sequence.ExecuteScalar());

            decimal price;

            using (var product = connection.CreateSqlCommand(
                transaction,
                "SELECT PROPRICE FROM tblProductInfo WHERE PROCODE=@code",
                ("@code", request.Code)))
            {
                var value = product.ExecuteScalar();

                if (value is null)
                    return Result<ReceiveStockResponse>.NotFoundError("Product not found.");

                price = Convert.ToDecimal(value);
            }

            using (var update = connection.CreateSqlCommand(
                transaction,
                "UPDATE tblProductInfo SET PROQTY=PROQTY+@qty WHERE PROCODE=@code",
                ("@qty", quantity),
                ("@code", request.Code)))
                if (update.ExecuteNonQuery() == 0)
                    return Result<ReceiveStockResponse>.ValidationError("Insufficient available stock.");

            using (var insert = connection.CreateSqlCommand(
                transaction,
                "INSERT INTO tblStockIn(TRANSNUM,PROCODE,DATERECEIVED,RECEIVEDQTY,RECEIVEDTOTPRICE) VALUES(@number,@code,@date,@qty,@total)",
                ("@number", number),
                ("@code", request.Code),
                ("@date", request.Date),
                ("@qty", quantity),
                ("@total", checked(price * quantity))))
                insert.ExecuteNonQuery();

            transaction.Commit();

            return Result<ReceiveStockResponse>.Success(new(number), "Stock recorded.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<ReceiveStockResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<ReceiveStockResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
