using Shared;
using System;
using System.Data;
using System.Linq;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.People.Departments;

public sealed class DepartmentsDeleteDepartmentService(IDatabaseConnections connections)
{
    public Result<DeleteDepartmentResponse> DeleteDepartment(DeleteDepartmentRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<DeleteDepartmentResponse>.InvalidDataError("Select a department.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(null, "DELETE FROM tbldepartment WHERE ID=@id", ("@id", id));
            int affected = connection.Execute(command);

            if (affected == 0)
                return Result<DeleteDepartmentResponse>.NotFoundError("Record not found.");

            return Result<DeleteDepartmentResponse>.Success(new(), "Department has been saved in the database.");
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
        {
            return Result<DeleteDepartmentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteDepartmentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
