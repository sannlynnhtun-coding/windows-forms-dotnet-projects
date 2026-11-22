using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.DeleteUnit;

public sealed class DeleteUnitService(IDatabaseConnections connections)
{
    public Result<DeleteUnitResponse> Execute(DeleteUnitRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.UNITID, out var valueUNITID))
            return Result<DeleteUnitResponse>.ValidationError("Enter a valid unitid.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "DELETE FROM Unit WHERE UNITID=@UNITID",
                ("@UNITID", valueUNITID));

            if (command.ExecuteNonQuery() == 0)
                return Result<DeleteUnitResponse>.NotFoundError("Record not found.");

            return Result<DeleteUnitResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<DeleteUnitResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteUnitResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
