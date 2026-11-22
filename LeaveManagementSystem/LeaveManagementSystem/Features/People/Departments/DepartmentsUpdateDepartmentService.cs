using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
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

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE tbldepartment SET DEPARTMENT=@name WHERE ID=@id",
                ("@name", request.Name),
                ("@id", id));
            int affected = command.ExecuteNonQuery();

            if (affected == 0)
                return Result<UpdateDepartmentResponse>.NotFoundError("Record not found.");

            return Result<UpdateDepartmentResponse>.Success(new(), "Department has been saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
