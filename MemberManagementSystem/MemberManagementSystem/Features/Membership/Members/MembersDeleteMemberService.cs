using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace MemberManagementSystem.Features.Membership.Members;

public sealed class MembersDeleteMemberService(MemberDatabase database)
{
    public Result<DeleteMemberResponse> DeleteMember(DeleteMemberRequest request)
    {
        #region Validate input

        if (request.Id <= 0)
            return Result<DeleteMemberResponse>.InvalidDataError("Select a member to delete.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM member WHERE ID=@id";

            command.Parameters.AddWithValue("@id", request.Id);

            return command.ExecuteNonQuery() == 0 ? Result<DeleteMemberResponse>.NotFoundError("Member not found.") : Result<DeleteMemberResponse>.Success(
                new(request.Id),
                "Successfully Deleted!");
        }
        catch (Exception ex)
        {
            return Result<DeleteMemberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
