using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.Catalog.Units;

public sealed class UnitsCreateUnitService(IDatabaseConnections connections)
{
    public Result<CreateUnitResponse> CreateUnit(CreateUnitRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty())
            return Result<CreateUnitResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO tblsettings(DESCRIPTION,PARA) VALUES(@name,'Unit')",
                ("@name", request.Name));
            int changed = command.ExecuteNonQuery();

            if (changed == 0)
                return Result<CreateUnitResponse>.NotFoundError("Record not found.");

            return Result<CreateUnitResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<CreateUnitResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateUnitResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
