using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.Payroll.PayrollProcessing;

public sealed class PayrollProcessingGetPayrollEmployeeService(IDatabaseConnections connections)
{
    public Result<GetPayrollEmployeeResponse> GetPayrollEmployee(GetPayrollEmployeeRequest request)
    {
        #region Validate input

        if (request.Code.IsNullOrZeroLength())
            return Result<GetPayrollEmployeeResponse>.NotFoundError("Employee not found.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT CONCAT(e.emp_fname,' ',e.emp_lname,' ',e.emp_mname) AS EmployeeName, ew.d_rate, ew.p_method FROM employee e JOIN employee_workinfo ew ON e.emp_code=ew.emp_code WHERE e.emp_code=@code",
                ("@code", request.Code));

            if (table.Rows.Count == 0)
                return Result<GetPayrollEmployeeResponse>.NotFoundError("Employee not found.");

            return Result<GetPayrollEmployeeResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetPayrollEmployeeResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPayrollEmployeeResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
