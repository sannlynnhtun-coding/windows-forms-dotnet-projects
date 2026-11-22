using Shared;
using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;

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
            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE member SET firstname=@firstname, lastname=@lastname, address=@address, age=@age, gender=@gender WHERE ID=@id";

            command.Parameters.AddWithValue("@id", request.Id);
            command.Parameters.AddWithValue("@firstname", request.Firstname);
            command.Parameters.AddWithValue("@lastname", request.Lastname);
            command.Parameters.AddWithValue("@address", request.Address);
            command.Parameters.AddWithValue("@age", request.Age);
            command.Parameters.AddWithValue("@gender", request.Gender);

            return command.ExecuteNonQuery() == 0 ? Result<UpdateMemberResponse>.NotFoundError("Member not found.") : Result<UpdateMemberResponse>.Success(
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
