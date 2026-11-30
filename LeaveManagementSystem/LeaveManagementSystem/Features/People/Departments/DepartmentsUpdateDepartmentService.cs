using Shared;
using System;
using System.Data;
using System.Linq;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.People.Departments;

public sealed class DepartmentsUpdateDepartmentService(IDatabaseConnections connections)
{
    public Result<UpdateDepartmentResponse> UpdateDepartment(UpdateDepartmentRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty())
            return Result<UpdateDepartmentResponse>.ValidationError("Enter a department.");

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<UpdateDepartmentResponse>.InvalidDataError("Select a department.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "UPDATE tbldepartment SET DEPARTMENT=@name WHERE ID=@id",
                ("@name", request.Name),
                ("@id", id));
            int affected = connection.Execute(command);

            if (affected == 0)
                return Result<UpdateDepartmentResponse>.NotFoundError("Record not found.");

            return Result<UpdateDepartmentResponse>.Success(new(), "Department has been saved in the database.");
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
        {
            return Result<UpdateDepartmentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateDepartmentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
