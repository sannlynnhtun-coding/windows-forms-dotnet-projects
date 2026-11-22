using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.GetUserDetails;

public sealed class GetUserDetailsService(IDatabaseConnections connections)
{
    public Result<GetUserDetailsResponse> Execute(GetUserDetailsRequest request)
    {
        #region Get User Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(connection, "SELECT * FROM tblUser WHERE USERID=@id", ("@id", request.Id));

            if (table.Rows.Count == 0)
                return Result<GetUserDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetUserDetailsResponse>.Success(new(table));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetUserDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetUserDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
