using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Stock.StockReturnHistory;

public sealed class StockReturnHistoryGetReturnedStockHistoryService(IDatabaseConnections connections)
{
    public Result<GetReturnedStockHistoryResponse> GetReturnedStockHistory(GetReturnedStockHistoryRequest request)
    {
        #region Get Returned Stock History

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT (`FIRSTNAME` || `LASTNAME`) as 'FULLNAME',`STOCKRETURNNUMBER` as 'TRANSACTION#',`NAME` as 'ITEMNAME', `RETURNDATE` FROM `tblstock_return` r, `tblitems` i,`tblperson` p WHERE i.`ITEMID`=r.`ITEMID` and r.`OWNER_CUS_ID` =p.`SUPLIERCUSTOMERID` and p.TYPE not in ('Suplier') AND STOCKRETURNNUMBER LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetReturnedStockHistoryResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetReturnedStockHistoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetReturnedStockHistoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
