using System;
using MemberManagementSystem.Shared;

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
            const string sql = "DELETE FROM member WHERE ID = @Id";

            var affectedRows = connection.Execute(sql, request);

            return affectedRows == 0 ? Result<DeleteMemberResponse>.NotFoundError("Member not found.") : Result<DeleteMemberResponse>.Success(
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
