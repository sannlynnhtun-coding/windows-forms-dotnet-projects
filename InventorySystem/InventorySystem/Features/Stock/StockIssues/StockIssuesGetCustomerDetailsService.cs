using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.Stock.StockIssues;

public sealed class StockIssuesGetCustomerDetailsService(IDatabaseConnections connections)
{
    public Result<GetCustomerDetailsResponse> GetCustomerDetails(GetCustomerDetailsRequest request)
    {
        #region Get Customer Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT * FROM tblperson WHERE SUPLIERCUSTOMERID=@id", ("@id", request.Id));

            if (table.Rows.Count == 0)
                return Result<GetCustomerDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetCustomerDetailsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetCustomerDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetCustomerDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
