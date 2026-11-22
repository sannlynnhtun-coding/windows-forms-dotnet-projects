using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.Departments;

public sealed class DepartmentsGetDepartmentDetailsService(IDatabaseConnections connections)
{
    public Result<GetDepartmentDetailsResponse> GetDepartmentDetails(GetDepartmentDetailsRequest request)
    {
        #region Get Department Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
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
