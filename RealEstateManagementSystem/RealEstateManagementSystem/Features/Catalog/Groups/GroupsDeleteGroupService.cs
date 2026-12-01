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

            var command = connection.Sql(
                null,
                "DELETE FROM ProductGroup WHERE GROUPID=@GROUPID",
                ("@GROUPID", valueGROUPID));

            if (connection.Execute(command) == 0)
                return Result<DeleteGroupResponse>.NotFoundError("Record not found.");

            return Result<DeleteGroupResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
