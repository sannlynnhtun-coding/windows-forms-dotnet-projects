using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.GetEmployeeLeaveReport;

public sealed class GetEmployeeLeaveReportService(IDatabaseConnections connections)
{
    public Result<GetEmployeeLeaveReportResponse> Execute(GetEmployeeLeaveReportRequest request)
    {
        #region Get Employee Leave Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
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
