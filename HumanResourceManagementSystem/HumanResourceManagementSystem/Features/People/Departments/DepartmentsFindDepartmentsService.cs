using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.Departments;

public sealed class DepartmentsFindDepartmentsService(IDatabaseConnections connections)
{
    public Result<FindDepartmentsResponse> FindDepartments(FindDepartmentsRequest request)
    {
        #region Find Departments

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT * FROM Dep_Details WHERE Dep_Name LIKE @value0",
                ("@value0", "%" + request.DepName + "%"));

            return Result<FindDepartmentsResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<FindDepartmentsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<FindDepartmentsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
