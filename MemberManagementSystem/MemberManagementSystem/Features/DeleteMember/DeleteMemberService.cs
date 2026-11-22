using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace MemberManagementSystem.Features.DeleteMember;

public sealed class DeleteMemberService(MemberDatabase database)
{
    public Result<DeleteMemberResponse> Execute(DeleteMemberRequest request)
    {
        #region Delete Member

        if (request.Id <= 0)
            return Result<DeleteMemberResponse>.InvalidDataError("Select a member to delete.");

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
