using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Stock.StockReturns;

public sealed class StockReturnsGetReturnTransactionsService(IDatabaseConnections connections)
{
    public Result<GetReturnTransactionsResponse> GetReturnTransactions(GetReturnTransactionsRequest request)
    {
        #region Get Return Transactions

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT DISTINCT TRANSACTIONNUMBER FROM tblstock_in_out WHERE REMARKS='StockOut'");

            return Result<GetReturnTransactionsResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetReturnTransactionsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetReturnTransactionsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
