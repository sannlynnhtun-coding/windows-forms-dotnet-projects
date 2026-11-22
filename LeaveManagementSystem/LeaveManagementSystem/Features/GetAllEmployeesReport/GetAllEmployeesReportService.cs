using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.GetAllEmployeesReport;

public sealed class GetAllEmployeesReportService(IDatabaseConnections connections)
{
    public Result<GetAllEmployeesReportResponse> Execute(GetAllEmployeesReportRequest request)
    {
        #region Get All Employees Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT  e.`EMPID`, concat( `emp_fname`,' ', `emp_lname`,' ', `emp_mname`) as 'Name' ,`emp_sex`,(`d_rate` * 14) as 'TwooWeeksSalary', `position`, `DEPARTMENT` FROM `employee` e ,`employee_workinfo` we  WHERE e.`EMPID`=we.`EMPID`");

            return Result<GetAllEmployeesReportResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetAllEmployeesReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetAllEmployeesReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
