using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.Groups;

public sealed class GroupsDeleteGroupService(IDatabaseConnections connections)
{
    public Result<DeleteGroupResponse> DeleteGroup(DeleteGroupRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.GROUPID, out var valueGROUPID))
            return Result<DeleteGroupResponse>.ValidationError("Enter a valid groupid.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "DELETE FROM ProductGroup WHERE GROUPID=@GROUPID",
                ("@GROUPID", valueGROUPID));

            if (command.ExecuteNonQuery() == 0)
                return Result<DeleteGroupResponse>.NotFoundError("Record not found.");

            return Result<DeleteGroupResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<DeleteGroupResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteGroupResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
