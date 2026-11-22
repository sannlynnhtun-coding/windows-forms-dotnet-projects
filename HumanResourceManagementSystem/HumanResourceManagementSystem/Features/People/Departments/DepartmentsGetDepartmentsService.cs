using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.Departments;

public sealed class DepartmentsGetDepartmentsService(IDatabaseConnections connections)
{
    public Result<GetDepartmentsResponse> GetDepartments(GetDepartmentsRequest request)
    {
        #region Get Departments

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT * FROM Dep_Details");

            return Result<GetDepartmentsResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetDepartmentsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetDepartmentsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
