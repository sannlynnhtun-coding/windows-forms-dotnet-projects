using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.UpdateUnit;

public sealed class UpdateUnitService(IDatabaseConnections connections)
{
    public Result<UpdateUnitResponse> Execute(UpdateUnitRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.UNITID, out var valueUNITID))
            return Result<UpdateUnitResponse>.ValidationError("Enter a valid unitid.");

        if (request.UNITNAME.IsNullOrEmpty())
            return Result<UpdateUnitResponse>.ValidationError("Enter a name.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "UPDATE Unit SET UNITNAME=@UNITNAME WHERE UNITID=@UNITID",
                ("@UNITID", valueUNITID),
                ("@UNITNAME", request.UNITNAME));

            if (command.ExecuteNonQuery() == 0)
                return Result<UpdateUnitResponse>.NotFoundError("Record not found.");

            return Result<UpdateUnitResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<UpdateUnitResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateUnitResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
