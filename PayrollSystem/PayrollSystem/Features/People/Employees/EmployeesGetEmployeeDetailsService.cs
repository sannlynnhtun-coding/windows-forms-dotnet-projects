using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.People.Employees;

public sealed class EmployeesGetEmployeeDetailsService(IDatabaseConnections connections)
{
    public Result<GetEmployeeDetailsResponse> GetEmployeeDetails(GetEmployeeDetailsRequest request)
    {
        #region Validate input

        if (request.Code.IsNullOrZeroLength())
            return Result<GetEmployeeDetailsResponse>.NotFoundError("Employee not found.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT e.*, ew.* FROM employee e JOIN employee_workinfo ew ON e.emp_code=ew.emp_code WHERE e.emp_code=@code",
                ("@code", request.Code));

            if (table.Rows.Count == 0)
                return Result<GetEmployeeDetailsResponse>.NotFoundError("Employee not found.");

            return Result<GetEmployeeDetailsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetEmployeeDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEmployeeDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
