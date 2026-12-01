using Shared;
using System;
using System.Data;
using System.Linq;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.People.Employees;

public sealed class EmployeesDeleteEmployeeService(IDatabaseConnections connections)
{
    public Result<DeleteEmployeeResponse> DeleteEmployee(DeleteEmployeeRequest request)
    {
        #region Validate input

        if (request.Code.IsNullOrEmpty())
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
                "DELETE FROM other_deduction WHERE emp_code=@code",
                ("@code", request.Code)));

            connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM employee_workinfo WHERE emp_code=@code",
                ("@code", request.Code)));

            if (connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM employee WHERE emp_code=@code",
                ("@code", request.Code))) == 0)
                return Result<DeleteEmployeeResponse>.NotFoundError("Employee not found.");

            transaction.Commit();

            return Result<DeleteEmployeeResponse>.Success(new(request.Code), "Employee has been deleted.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
