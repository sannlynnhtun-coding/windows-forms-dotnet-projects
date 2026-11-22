using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.Stock.StockIssues;

public sealed class StockIssuesGetAvailableStockService(IDatabaseConnections connections)
{
    public Result<GetAvailableStockResponse> GetAvailableStock(GetAvailableStockRequest request)
    {
        #region Get Available Stock

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT ITEMID AS 'Item Id',NAME AS Name,DESCRIPTION AS Description,PRICE AS Price,QTY AS 'Available Quantity' FROM tblitems WHERE NAME LIKE @search OR ITEMID=@id",
                ("@search", "%" + request.Search + "%"),
                ("@id", request.Search));

            return Result<GetAvailableStockResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetAvailableStockResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetAvailableStockResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
