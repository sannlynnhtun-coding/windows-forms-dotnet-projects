using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.Units;

public sealed class UnitsDeleteUnitService(IDatabaseConnections connections)
{
    public Result<DeleteUnitResponse> DeleteUnit(DeleteUnitRequest request)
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

            var command = connection.Sql(
                null,
                "DELETE FROM Unit WHERE UNITID=@UNITID",
                ("@UNITID", valueUNITID));

            if (connection.Execute(command) == 0)
                return Result<DeleteUnitResponse>.NotFoundError("Record not found.");

            return Result<DeleteUnitResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
