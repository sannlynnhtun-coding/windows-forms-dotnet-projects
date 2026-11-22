using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetEstateCustomerDetails;

public sealed class GetEstateCustomerDetailsService(IDatabaseConnections connections)
{
    public Result<GetEstateCustomerDetailsResponse> Execute(GetEstateCustomerDetailsRequest request)
    {
        #region Get Estate Customer Details

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = Sql.Read(connection, "SELECT * FROM Customer WHERE CUSTOMERNAME=@name", ("@name", request.Name));

            if (rows.Rows.Count == 0)
                return Result<GetEstateCustomerDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetEstateCustomerDetailsResponse>.Success(new(rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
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
