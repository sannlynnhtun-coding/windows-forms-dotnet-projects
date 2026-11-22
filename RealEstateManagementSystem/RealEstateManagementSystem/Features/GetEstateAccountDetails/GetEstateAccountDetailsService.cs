using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetEstateAccountDetails;

public sealed class GetEstateAccountDetailsService(IDatabaseConnections connections)
{
    public Result<GetEstateAccountDetailsResponse> Execute(GetEstateAccountDetailsRequest request)
    {
        #region Get Estate Account Details

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = Sql.Read(connection, "SELECT * FROM Account WHERE ACCOUNTNAME=@name", ("@name", request.Name));

            if (rows.Rows.Count == 0)
                return Result<GetEstateAccountDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetEstateAccountDetailsResponse>.Success(new(rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetEstateAccountDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEstateAccountDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
