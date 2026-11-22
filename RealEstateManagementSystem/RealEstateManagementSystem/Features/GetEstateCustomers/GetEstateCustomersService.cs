using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetEstateCustomers;

public sealed class GetEstateCustomersService(IDatabaseConnections connections)
{
    public Result<GetEstateCustomersResponse> Execute(GetEstateCustomersRequest request)
    {
        #region Get Estate Customers

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = Sql.Read(connection, "SELECT * FROM Customer");

            return Result<GetEstateCustomersResponse>.Success(new(rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetEstateCustomersResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEstateCustomersResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
