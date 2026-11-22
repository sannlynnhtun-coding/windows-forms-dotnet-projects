using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.People.Employees;

public sealed class EmployeesGetNextEmployeeNumberService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<GetNextEmployeeNumberResponse> GetNextEmployeeNumber(GetNextEmployeeNumberRequest request)
    {
        #region Get Next Employee Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string id = connection.ReadYearlySequence(null, "employee", clock);

            return id.IsNullOrZeroLength() ? Result<GetNextEmployeeNumberResponse>.NotFoundError(
                "The employee numbering counter is not configured.") : Result<GetNextEmployeeNumberResponse>.Success(
                new(
                id));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetNextEmployeeNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextEmployeeNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
