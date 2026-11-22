using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.Groups;

public sealed class GroupsCreateGroupService(IDatabaseConnections connections)
{
    public Result<CreateGroupResponse> CreateGroup(CreateGroupRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.GROUPID, out var valueGROUPID))
            return Result<CreateGroupResponse>.ValidationError("Enter a valid groupid.");

        if (request.GROUPNAME.IsNullOrEmpty())
            return Result<CreateGroupResponse>.ValidationError("Enter a name.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO ProductGroup(GROUPID,GROUPNAME) VALUES(@GROUPID,@GROUPNAME)",
                ("@GROUPID", valueGROUPID),
                ("@GROUPNAME", request.GROUPNAME));

            if (command.ExecuteNonQuery() == 0)
                return Result<CreateGroupResponse>.NotFoundError("Record not found.");

            return Result<CreateGroupResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CreateGroupResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateGroupResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
