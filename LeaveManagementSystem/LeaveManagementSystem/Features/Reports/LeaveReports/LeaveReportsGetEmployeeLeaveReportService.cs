using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.Reports.LeaveReports;

public sealed class LeaveReportsGetEmployeeLeaveReportService(IDatabaseConnections connections)
{
    public Result<GetEmployeeLeaveReportResponse> GetEmployeeLeaveReport(GetEmployeeLeaveReportRequest request)
    {
        #region Get Employee Leave Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT concat(`emp_fname`, ' ',`emp_lname`),`LEAVEAPPLIED`,`LEAVEDATE`,`LEAVEENDDATE`, `NODAYS` ,`REMAININGLEAVE`,  `DEFAULTLEAVE`  FROM `employee` e,`leave` l WHERE e.`EMPID`=l.`EMPID` AND e.EMPID=@id",
                ("@id", request.Id));

            return Result<GetEmployeeLeaveReportResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetEmployeeLeaveReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEmployeeLeaveReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
