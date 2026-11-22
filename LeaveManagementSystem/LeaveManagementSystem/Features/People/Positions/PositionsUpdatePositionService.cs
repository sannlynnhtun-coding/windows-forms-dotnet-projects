using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.People.Positions;

public sealed class PositionsUpdatePositionService(IDatabaseConnections connections)
{
    public Result<UpdatePositionResponse> UpdatePosition(UpdatePositionRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty())
            return Result<UpdatePositionResponse>.ValidationError("Enter a position.");

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<UpdatePositionResponse>.InvalidDataError("Select a position.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE tblsettings SET DESCRIPTION=@name WHERE ID=@id AND FORTHE='Position'",
                ("@name", request.Name),
                ("@id", id));
            int affected = command.ExecuteNonQuery();

            if (affected == 0)
                return Result<UpdatePositionResponse>.NotFoundError("Record not found.");

            return Result<UpdatePositionResponse>.Success(new(), "Position has been saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<UpdatePositionResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdatePositionResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
