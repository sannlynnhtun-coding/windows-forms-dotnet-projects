using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.DeleteEmployee;

public sealed class DeleteEmployeeService(IDatabaseConnections connections)
{
    public Result<DeleteEmployeeResponse> Execute(DeleteEmployeeRequest request)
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

            using (var command = Sql.Command(
                connection,
                transaction,
                "DELETE FROM other_deduction WHERE emp_code=@code",
                ("@code", request.Code)))
                command.ExecuteNonQuery();

            using (var command = Sql.Command(
                connection,
                transaction,
                "DELETE FROM employee_workinfo WHERE emp_code=@code",
                ("@code", request.Code)))
                command.ExecuteNonQuery();

            using (var command = Sql.Command(
                connection,
                transaction,
                "DELETE FROM employee WHERE emp_code=@code",
                ("@code", request.Code)))
                if (command.ExecuteNonQuery() == 0)
                    return Result<DeleteEmployeeResponse>.NotFoundError("Employee not found.");

            transaction.Commit();

            return Result<DeleteEmployeeResponse>.Success(new(request.Code), "Employee has been deleted.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
