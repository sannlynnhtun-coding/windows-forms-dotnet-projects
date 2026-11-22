using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.GetReturnedStockHistory;

public sealed class GetReturnedStockHistoryService(IDatabaseConnections connections)
{
    public Result<GetReturnedStockHistoryResponse> Execute(GetReturnedStockHistoryRequest request)
    {
        #region Get Returned Stock History

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT concat(`FIRSTNAME`, `LASTNAME`) as 'FULLNAME',`STOCKRETURNNUMBER` as 'TRANSACTION#',`NAME` as 'ITEMNAME', `RETURNDATE` FROM `tblstock_return` r, `tblitems` i,`tblperson` p WHERE i.`ITEMID`=r.`ITEMID` and r.`OWNER_CUS_ID` =p.`SUPLIERCUSTOMERID` and p.TYPE not in ('Suplier') AND STOCKRETURNNUMBER LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetReturnedStockHistoryResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
