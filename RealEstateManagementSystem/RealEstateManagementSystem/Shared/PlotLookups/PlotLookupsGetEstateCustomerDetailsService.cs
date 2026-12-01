using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Shared.PlotLookups;

public sealed class PlotLookupsGetEstateCustomerDetailsService(IDatabaseConnections connections)
{
    public Result<GetEstateCustomerDetailsResponse> GetEstateCustomerDetails(GetEstateCustomerDetailsRequest request)
    {
        #region Get Estate Customer Details

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = connection.ReadTable("SELECT * FROM Customer WHERE CUSTOMERNAME=@name", ("@name", request.Name));

            if (rows.Rows.Count == 0)
                return Result<GetEstateCustomerDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetEstateCustomerDetailsResponse>.Success(new(rows));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetEstateCustomerDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEstateCustomerDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
