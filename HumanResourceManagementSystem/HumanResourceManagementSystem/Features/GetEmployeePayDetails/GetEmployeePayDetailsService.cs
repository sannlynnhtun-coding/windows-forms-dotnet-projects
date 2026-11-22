using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.GetEmployeePayDetails;

public sealed class GetEmployeePayDetailsService(IDatabaseConnections connections)
{
    public Result<GetEmployeePayDetailsResponse> Execute(GetEmployeePayDetailsRequest request)
    {
        #region Get Employee Pay Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "select * From Emp_Details WHERE Emp_Id = @value0",
                ("@value0", request.Search));

            if (table.Rows.Count == 0)
                return Result<GetEmployeePayDetailsResponse>.NotFoundError("No matching record.");

            return Result<GetEmployeePayDetailsResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetEmployeePayDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEmployeePayDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
