using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.Stock.StockIssueHistory;

public sealed class StockIssueHistoryGetStockOutHistoryService(IDatabaseConnections connections)
{
    public Result<GetStockOutHistoryResponse> GetStockOutHistory(GetStockOutHistoryRequest request)
    {
        #region Get Stock Out History

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT  `TRANSACTIONNUMBER` as ID,concat(`FIRSTNAME`, `LASTNAME`) as 'CUSTOMER',`NAME` as 'ITEMNAME', `DESCRIPTION`, `PRICE`, `TRANSACTIONDATE` as DATE, o.`QTY`, `TOTALPRICE` FROM  `tblperson` p,`tblstock_in_out` o ,`tblitems` i WHERE REMARKS='StockOut' and i.`ITEMID`=o.`ITEMID` and p.`SUPLIERCUSTOMERID`=o.`SUPLIERCUSTOMERID` and p.TYPE = 'Customer' AND (NAME like @search OR  TRANSACTIONNUMBER like @search)",
                ("@search", "%" + request.Search + "%"));

            return Result<GetStockOutHistoryResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetStockOutHistoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetStockOutHistoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
