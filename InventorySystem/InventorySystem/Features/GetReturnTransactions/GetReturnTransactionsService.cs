using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.GetReturnTransactions;

public sealed class GetReturnTransactionsService(IDatabaseConnections connections)
{
    public Result<GetReturnTransactionsResponse> Execute(GetReturnTransactionsRequest request)
    {
        #region Get Return Transactions

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT DISTINCT TRANSACTIONNUMBER FROM tblstock_in_out WHERE REMARKS='StockOut'");

            return Result<GetReturnTransactionsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
