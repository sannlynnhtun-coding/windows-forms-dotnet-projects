using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Stock.StockBalances;

public sealed class StockBalancesGetEstateStockService(IDatabaseConnections connections)
{
    public Result<GetEstateStockResponse> GetEstateStock(GetEstateStockRequest request)
    {
        #region Get Estate Stock

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = connection.ReadTable(
                "SELECT ITEMID,ITEMNAME,SUM(IIF(INQTY IS NULL,0,INQTY)) AS TOTALINQTY,SUM(IIF(OUTQTY IS NULL,0,OUTQTY)) AS TOTALOUTQTY,SUM(IIF(INQTY IS NULL,0,INQTY))-SUM(IIF(OUTQTY IS NULL,0,OUTQTY)) AS CURRENTSTOCK FROM INVENTORY GROUP BY ITEMID,ITEMNAME");

            return Result<GetEstateStockResponse>.Success(new(rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetEstateStockResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEstateStockResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
