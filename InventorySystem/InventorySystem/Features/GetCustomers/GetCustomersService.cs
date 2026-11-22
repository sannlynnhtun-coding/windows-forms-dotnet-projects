using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.GetCustomers;

public sealed class GetCustomersService(IDatabaseConnections connections)
{
    public Result<GetCustomersResponse> Execute(GetCustomersRequest request)
    {
        #region Get Customers

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(connection, "SELECT SUPLIERCUSTOMERID FROM tblperson WHERE TYPE='CUSTOMER'");

            return Result<GetCustomersResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
