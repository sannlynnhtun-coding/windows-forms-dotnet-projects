using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.GetUserDetails;

public sealed class GetUserDetailsService(IDatabaseConnections connections)
{
    public Result<GetUserDetailsResponse> Execute(GetUserDetailsRequest request)
    {
        #region Get User Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT * FROM Login Where Login_id = @value0",
                ("@value0", request.Search));

            if (table.Rows.Count == 0)
                return Result<GetUserDetailsResponse>.NotFoundError("No matching record.");

            return Result<GetUserDetailsResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetUserDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetUserDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
