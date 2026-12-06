using System;
using System.Collections.Generic;
using MemberManagementSystem.Shared;

namespace MemberManagementSystem.Features.Membership.Members;

public sealed class MembersGetMembersService(MemberDatabase database)
{
    public Result<GetMembersResponse> GetMembers(GetMembersRequest request)
    {
        #region Get Members

        try
        {
            using var connection = database.OpenConnection();
            const string sql = """
                SELECT ID AS Id, COALESCE(CAST(firstname AS TEXT), '') AS Firstname,
                       COALESCE(CAST(lastname AS TEXT), '') AS Lastname,
                       COALESCE(CAST(address AS TEXT), '') AS Address,
                       COALESCE(CAST(age AS TEXT), '') AS Age,
                       COALESCE(CAST(gender AS TEXT), '') AS Gender
                FROM member
                ORDER BY ID
                """;
            using var reader = connection.ExecuteReader(sql);
            var members = new List<GetMembersItem>();

            while (reader.Read())
            {
                members.Add(
                    new(
                    reader.GetInt64(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5)));
            }

            return Result<GetMembersResponse>.Success(new(members));
        }
        catch (Exception ex)
        {
            return Result<GetMembersResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
