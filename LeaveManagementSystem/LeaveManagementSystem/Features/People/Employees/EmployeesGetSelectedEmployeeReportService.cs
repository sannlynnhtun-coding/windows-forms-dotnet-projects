using Shared;
using System;
using System.Data;
using System.Linq;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.People.Employees;

public sealed class EmployeesGetSelectedEmployeeReportService(IDatabaseConnections connections)
{
    public Result<GetSelectedEmployeeReportResponse> GetSelectedEmployeeReport(GetSelectedEmployeeReportRequest request)
    {
        #region Get Selected Employee Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT  e.`EMPID`, `emp_fname`, `emp_lname`, `emp_mname`,`address`, `contact`, `status`, `emp_sex`, round( (((julianday(date('now','localtime'))-julianday(date(`birth_date`))) /12) /31))  AS 'Age',`d_rate`, `position`, `d_hired`,(`d_rate` * 15) as 'Salary', `DEPARTMENT`, `REMAININGLEAVE`, `DEFAULTLEAVE`  ,w_type FROM  `employee` e,  `employee_workinfo` w  WHERE e.EMPID = w.EMPID AND e.EMPID=@id",
                ("@id", request.Id));

            return Result<GetSelectedEmployeeReportResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
        {
            return Result<GetSelectedEmployeeReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetSelectedEmployeeReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
