using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.People.Employees;

public sealed class EmployeesGetEmployeeDetailsService(IDatabaseConnections connections)
{
    public Result<GetEmployeeDetailsResponse> GetEmployeeDetails(GetEmployeeDetailsRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty())
            return Result<GetEmployeeDetailsResponse>.NotFoundError("Record not found.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT e.*,w.* FROM employee e JOIN employee_workinfo w ON e.EMPID=w.EMPID WHERE e.EMPID=@id",
                ("@id", request.Id));

            if (table.Rows.Count == 0)
                return Result<GetEmployeeDetailsResponse>.NotFoundError("Record not found.");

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
