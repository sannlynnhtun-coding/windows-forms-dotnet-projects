using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.Leave.LeaveHistory;

public sealed class LeaveHistoryGetLeaveHistoryService(IDatabaseConnections connections)
{
    public Result<GetLeaveHistoryResponse> GetLeaveHistory(GetLeaveHistoryRequest request)
    {
        #region Get Leave History

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT e.EMPID AS 'Employee Id',CONCAT(emp_fname,' ',emp_lname) AS Name,LEAVEFORMAT AS Status,LEAVEAPPLIED AS 'Applied Leave',TIME(DATEFROM) AS 'From',TIME(DATETO) AS 'To',DATE(LEAVEDATE) AS 'Start of Date Leave',LEAVEENDDATE AS 'End of Date Leave',NODAYS AS 'No. Days',REASON AS Reasons FROM employee e JOIN `leave` l ON e.EMPID=l.EMPID WHERE e.EMPID LIKE @search OR CONCAT(emp_fname,' ',emp_lname) LIKE @search",
                ("@search", "%" + (request.Search ?? string.Empty) + "%"));

            return Result<GetLeaveHistoryResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetLeaveHistoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetLeaveHistoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
