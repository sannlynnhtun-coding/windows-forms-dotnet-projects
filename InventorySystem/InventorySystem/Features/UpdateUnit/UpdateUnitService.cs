using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.UpdateUnit;

public sealed class UpdateUnitService(IDatabaseConnections connections)
{
    public Result<UpdateUnitResponse> Execute(UpdateUnitRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Name.IsNullOrEmpty())
            return Result<UpdateUnitResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "UPDATE tblsettings SET DESCRIPTION=@name WHERE ID=@id AND PARA='Unit'",
                ("@id", request.Id),
                ("@name", request.Name));
            int changed = command.ExecuteNonQuery();

            if (changed == 0)
                return Result<UpdateUnitResponse>.NotFoundError("Record not found.");

            return Result<UpdateUnitResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
