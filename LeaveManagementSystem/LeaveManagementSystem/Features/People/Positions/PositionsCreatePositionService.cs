using Shared;
using System;
using System.Data;
using System.Linq;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.People.Positions;

public sealed class PositionsCreatePositionService(IDatabaseConnections connections)
{
    public Result<CreatePositionResponse> CreatePosition(CreatePositionRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty())
            return Result<CreatePositionResponse>.ValidationError("Enter a position.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "INSERT INTO tblsettings (DESCRIPTION,FORTHE) VALUES (@name,'Position')",
                ("@name", request.Name));
            int affected = connection.Execute(command);

            return Result<CreatePositionResponse>.Success(new(), "Position has been saved in the database.");
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
        {
            return Result<CreatePositionResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreatePositionResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
