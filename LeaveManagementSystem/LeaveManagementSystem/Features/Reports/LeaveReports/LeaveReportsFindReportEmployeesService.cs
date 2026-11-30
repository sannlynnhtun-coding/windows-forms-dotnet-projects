using Shared;
using System;
using System.Data;
using System.Linq;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.Reports.LeaveReports;

public sealed class LeaveReportsFindReportEmployeesService(IDatabaseConnections connections)
{
    public Result<FindReportEmployeesResponse> FindReportEmployees(FindReportEmployeesRequest request)
    {
        #region Find Report Employees

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string field = request.Field switch
            {
                "First Name" => "emp_fname",
                "Last Name" => "emp_lname",
                _ => "EMPID"
            };
            var table = connection.ReadTable(
                "SELECT EMPID AS 'Employee Id',(emp_fname || ' ' || emp_lname) AS Name FROM employee WHERE " + field + " LIKE @search",
                ("@search", "%" + (request.Search ?? string.Empty) + "%"));

            return Result<FindReportEmployeesResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
        {
            return Result<FindReportEmployeesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<FindReportEmployeesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
