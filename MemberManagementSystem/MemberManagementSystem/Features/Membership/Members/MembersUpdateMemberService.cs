using Shared;
using System;
using MemberManagementSystem.Shared;

namespace MemberManagementSystem.Features.Membership.Members;

public sealed class MembersUpdateMemberService(MemberDatabase database)
{
    public Result<UpdateMemberResponse> UpdateMember(UpdateMemberRequest request)
    {
        #region Validate input

        if (request.Id <= 0)
            return Result<UpdateMemberResponse>.InvalidDataError("Select a member to update.");

        if (request.Firstname.IsNullOrEmpty() || request.Lastname.IsNullOrEmpty()
            || request.Address.IsNullOrEmpty()
            || request.Age.IsNullOrEmpty()
            || request.Gender.IsNullOrEmpty())
            return Result<UpdateMemberResponse>.ValidationError("Required Field!");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = database.OpenConnection();
            const string sql = """
                UPDATE member
                SET firstname = @Firstname, lastname = @Lastname, address = @Address, age = @Age, gender = @Gender
                WHERE ID = @Id
                """;

            var affectedRows = connection.Execute(sql, request);

            return affectedRows == 0 ? Result<UpdateMemberResponse>.NotFoundError("Member not found.") : Result<UpdateMemberResponse>.Success(
                new(request.Id),
                "Successfully Updated!");
        }
        catch (Exception ex)
        {
            return Result<UpdateMemberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
