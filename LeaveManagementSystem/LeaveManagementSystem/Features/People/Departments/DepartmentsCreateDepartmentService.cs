using Shared;
using System;
using System.Data;
using System.Linq;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.People.Departments;

public sealed class DepartmentsCreateDepartmentService(IDatabaseConnections connections)
{
    public Result<CreateDepartmentResponse> CreateDepartment(CreateDepartmentRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty())
            return Result<CreateDepartmentResponse>.ValidationError("Enter a department.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "INSERT INTO tbldepartment (DEPARTMENT) VALUES (@name)",
                ("@name", request.Name));
            int affected = connection.Execute(command);

            return Result<CreateDepartmentResponse>.Success(new(), "Department has been saved in the database.");
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
        {
            return Result<CreateDepartmentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateDepartmentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
