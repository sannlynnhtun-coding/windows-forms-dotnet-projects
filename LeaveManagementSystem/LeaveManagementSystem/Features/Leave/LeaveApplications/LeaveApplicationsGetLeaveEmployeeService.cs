using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.Leave.LeaveApplications;

public sealed class LeaveApplicationsGetLeaveEmployeeService(IDatabaseConnections connections)
{
    public Result<GetLeaveEmployeeResponse> GetLeaveEmployee(GetLeaveEmployeeRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty())
            return Result<GetLeaveEmployeeResponse>.NotFoundError("Record not found.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT e.EMPID,w.d_rate,w.position,w.DEPARTMENT,w.w_type,e.REMAININGLEAVE FROM employee e JOIN employee_workinfo w ON e.EMPID=w.EMPID WHERE e.EMPID=@id",
                ("@id", request.Id));

            if (table.Rows.Count == 0)
                return Result<GetLeaveEmployeeResponse>.NotFoundError("Record not found.");

            return Result<GetLeaveEmployeeResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetLeaveEmployeeResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetLeaveEmployeeResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
