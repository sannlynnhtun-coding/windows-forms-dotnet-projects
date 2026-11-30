using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Catalog.Units;

public sealed class UnitsDeleteUnitService(IDatabaseConnections connections)
{
    public Result<DeleteUnitResponse> DeleteUnit(DeleteUnitRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty())
            return Result<DeleteUnitResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "DELETE FROM tblsettings WHERE ID=@id AND PARA='Unit'",
                ("@id", request.Id));
            int changed = connection.Execute(command);

            if (changed == 0)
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
