using Shared;
using System;
using System.Data;
using System.Linq;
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

            var command = connection.Sql(
                null,
                "UPDATE tblsettings SET DESCRIPTION=@name WHERE ID=@id AND FORTHE='Position'",
                ("@name", request.Name),
                ("@id", id));
            int affected = connection.Execute(command);

            if (affected == 0)
                return Result<UpdatePositionResponse>.NotFoundError("Record not found.");

            return Result<UpdatePositionResponse>.Success(new(), "Position has been saved in the database.");
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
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
