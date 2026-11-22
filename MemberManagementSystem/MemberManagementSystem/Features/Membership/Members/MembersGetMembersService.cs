using System;
using System.Collections.Generic;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace MemberManagementSystem.Features.Membership.Members;

public sealed class MembersGetMembersService(MemberDatabase database)
{
    public Result<GetMembersResponse> GetMembers(GetMembersRequest request)
    {
        #region Get Members

        try
        {
            using var connection = database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT ID, firstname, lastname, address, age, gender FROM member ORDER BY ID";

            using var reader = command.ExecuteReader();
            var members = new List<GetMembersItem>();

            while (reader.Read())
                members.Add(
                    new(
                    reader.GetInt64(0),
                    Convert.ToString(reader[1]),
                    Convert.ToString(reader[2]),
                    Convert.ToString(reader[3]),
                    Convert.ToString(reader[4]),
                    Convert.ToString(reader[5])));

            return Result<GetMembersResponse>.Success(new(members));
        }
        catch (Exception ex)
        {
            return Result<GetMembersResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
