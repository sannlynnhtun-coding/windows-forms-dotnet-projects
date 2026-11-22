using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.Stock.StockReturns;

public sealed class StockReturnsGetReturnableStockService(IDatabaseConnections connections)
{
    public Result<GetReturnableStockResponse> GetReturnableStock(GetReturnableStockRequest request)
    {
        #region Get Returnable Stock

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT i.ITEMID,NAME,DESCRIPTION,PRICE,TRANSACTIONDATE,o.QTY,TOTALPRICE,STOCKOUTID FROM tblitems i JOIN tblstock_in_out o ON i.ITEMID=o.ITEMID WHERE TRANSACTIONNUMBER=@id AND REMARKS='StockOut'",
                ("@id", request.TransactionId));

            return Result<GetReturnableStockResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetReturnableStockResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetReturnableStockResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
