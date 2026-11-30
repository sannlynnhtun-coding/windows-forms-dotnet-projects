using Shared;
using System;
using MemberManagementSystem.Shared;

namespace MemberManagementSystem.Features.Membership.Members;

public sealed class MembersCreateMemberService(MemberDatabase database)
{
    public Result<CreateMemberResponse> CreateMember(CreateMemberRequest request)
    {
        #region Validate input

        if (request.Firstname.IsNullOrEmpty() || request.Lastname.IsNullOrEmpty()
            || request.Address.IsNullOrEmpty()
            || request.Age.IsNullOrEmpty()
            || request.Gender.IsNullOrEmpty())
            return Result<CreateMemberResponse>.ValidationError("Required Field!");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = database.OpenConnection();
            const string sql = """
                INSERT INTO member (firstname, lastname, address, age, gender)
                VALUES (@Firstname, @Lastname, @Address, @Age, @Gender)
                RETURNING ID
                """;

            var id = connection.QuerySingle<long>(sql, request);

            return Result<CreateMemberResponse>.Success(new(id), "Successfully Created!");
        }
        catch (Exception ex)
        {
            return Result<CreateMemberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
