using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.Groups;

public sealed class GroupsUpdateGroupService(IDatabaseConnections connections)
{
    public Result<UpdateGroupResponse> UpdateGroup(UpdateGroupRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.GROUPID, out var valueGROUPID))
            return Result<UpdateGroupResponse>.ValidationError("Enter a valid groupid.");

        if (request.GROUPNAME.IsNullOrEmpty())
            return Result<UpdateGroupResponse>.ValidationError("Enter a name.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var command = connection.Sql(
                null,
                "UPDATE ProductGroup SET GROUPNAME=@GROUPNAME WHERE GROUPID=@GROUPID",
                ("@GROUPID", valueGROUPID),
                ("@GROUPNAME", request.GROUPNAME));

            if (connection.Execute(command) == 0)
                return Result<UpdateGroupResponse>.NotFoundError("Record not found.");

            return Result<UpdateGroupResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<UpdateGroupResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateGroupResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
