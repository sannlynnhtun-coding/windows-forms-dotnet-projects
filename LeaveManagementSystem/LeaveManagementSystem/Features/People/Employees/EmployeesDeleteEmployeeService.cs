using Shared;
using System;
using System.Data;
using System.Linq;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.People.Employees;

public sealed class EmployeesDeleteEmployeeService(IDatabaseConnections connections)
{
    public Result<DeleteEmployeeResponse> DeleteEmployee(DeleteEmployeeRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty())
            return Result<DeleteEmployeeResponse>.InvalidDataError("Select an employee.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM employee_workinfo WHERE EMPID=@id",
                ("@id", request.Id)));

            if (connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM employee WHERE EMPID=@id",
                ("@id", request.Id))) == 0)
                return Result<DeleteEmployeeResponse>.NotFoundError("Employee not found.");

            transaction.Commit();

            return Result<DeleteEmployeeResponse>.Success(new(request.Id), "Employee has been deleted.");
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
        {
            return Result<DeleteEmployeeResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteEmployeeResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
