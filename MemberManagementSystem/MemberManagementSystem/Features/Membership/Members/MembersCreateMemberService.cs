using Shared;
using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;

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
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO member (firstname, lastname, address, age, gender) VALUES (@firstname, @lastname, @address, @age, @gender)";

            command.Parameters.AddWithValue("@firstname", request.Firstname);
            command.Parameters.AddWithValue("@lastname", request.Lastname);
            command.Parameters.AddWithValue("@address", request.Address);
            command.Parameters.AddWithValue("@age", request.Age);
            command.Parameters.AddWithValue("@gender", request.Gender);

            command.ExecuteNonQuery();

            return Result<CreateMemberResponse>.Success(new(connection.LastInsertRowId), "Successfully Created!");
        }
        catch (Exception ex)
        {
            return Result<CreateMemberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
