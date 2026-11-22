using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.DeleteUnit;

public sealed class DeleteUnitService(IDatabaseConnections connections)
{
    public Result<DeleteUnitResponse> Execute(DeleteUnitRequest request)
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

            using var command = Sql.Command(
                connection,
                null,
                "DELETE FROM tblsettings WHERE ID=@id AND PARA='Unit'",
                ("@id", request.Id));
            int changed = command.ExecuteNonQuery();

            if (changed == 0)
                return Result<DeleteUnitResponse>.NotFoundError("Record not found.");

            return Result<DeleteUnitResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
