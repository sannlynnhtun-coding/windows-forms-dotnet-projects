using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Stock.StockIssues;

public sealed class StockIssuesGetCustomersService(IDatabaseConnections connections)
{
    public Result<GetCustomersResponse> GetCustomers(GetCustomersRequest request)
    {
        #region Get Customers

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT SUPLIERCUSTOMERID FROM tblperson WHERE TYPE='CUSTOMER'");

            return Result<GetCustomersResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetCustomersResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetCustomersResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
