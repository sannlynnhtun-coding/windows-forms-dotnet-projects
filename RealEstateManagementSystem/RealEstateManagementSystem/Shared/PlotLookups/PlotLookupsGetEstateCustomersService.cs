using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Shared.PlotLookups;

public sealed class PlotLookupsGetEstateCustomersService(IDatabaseConnections connections)
{
    public Result<GetEstateCustomersResponse> GetEstateCustomers(GetEstateCustomersRequest request)
    {
        #region Get Estate Customers

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = connection.ReadTable("SELECT * FROM Customer");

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
