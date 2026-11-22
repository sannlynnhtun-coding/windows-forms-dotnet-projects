using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Stock.StockReceipts;

public sealed class StockReceiptsGetStockReceiptsService(IDatabaseConnections connections)
{
    public Result<GetStockReceiptsResponse> GetStockReceipts(GetStockReceiptsRequest request)
    {
        #region Get Stock Receipts

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT TRANSNUM AS [Transaction#], P.PROCODE as [ProductCode],PRONAME AS [Product],  PROPRICE  as Price, (PRODESC + ' [' + CATEGORY + ']') AS [Description],DATERECEIVED AS [TransactionDate],RECEIVEDQTY AS [Quantity], RECEIVEDTOTPRICE AS [TotalPrice]  FROM tblStockIn as S, tblProductInfo AS P WHERE S.PROCODE=P.PROCODE AND (P.PROCODE+' '+PRONAME+' '+PRODESC+' '+CATEGORY) LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetStockReceiptsResponse>.Success(new(table));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetStockReceiptsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetStockReceiptsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
