using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.Employees;

public sealed class EmployeesDeleteEmployeeService(IDatabaseConnections connections)
{
    public Result<DeleteEmployeeResponse> DeleteEmployee(DeleteEmployeeRequest request)
    {
        #region Validate input

        if (request.NIC.IsNullOrEmpty())
            return Result<DeleteEmployeeResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "DELETE FROM Emp_Details  WHERE (NIC = @nic)",
                ("@nic", request.NIC));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<DeleteEmployeeResponse>.NotFoundError("Record not found.");

            return Result<DeleteEmployeeResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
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
