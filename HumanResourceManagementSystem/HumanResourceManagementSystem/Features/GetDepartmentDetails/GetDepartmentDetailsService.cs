using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.GetDepartmentDetails;

public sealed class GetDepartmentDetailsService(IDatabaseConnections connections)
{
    public Result<GetDepartmentDetailsResponse> Execute(GetDepartmentDetailsRequest request)
    {
        #region Get Department Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "select * from Dep_Details where Dep_Name = @value0",
                ("@value0", request.Search));

            if (table.Rows.Count == 0)
                return Result<GetDepartmentDetailsResponse>.NotFoundError("No matching record.");

            return Result<GetDepartmentDetailsResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetDepartmentDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetDepartmentDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
