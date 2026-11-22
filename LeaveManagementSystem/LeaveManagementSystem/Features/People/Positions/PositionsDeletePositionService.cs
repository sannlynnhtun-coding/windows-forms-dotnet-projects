using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.People.Positions;

public sealed class PositionsDeletePositionService(IDatabaseConnections connections)
{
    public Result<DeletePositionResponse> DeletePosition(DeletePositionRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<DeletePositionResponse>.InvalidDataError("Select a position.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "DELETE FROM tblsettings WHERE ID=@id AND FORTHE='Position'",
                ("@id", id));
            int affected = command.ExecuteNonQuery();

            if (affected == 0)
                return Result<DeletePositionResponse>.NotFoundError("Record not found.");

            return Result<DeletePositionResponse>.Success(new(), "Position has been saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<DeletePositionResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeletePositionResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
