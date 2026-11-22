using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.FindReportEmployees;

public sealed class FindReportEmployeesService(IDatabaseConnections connections)
{
    public Result<FindReportEmployeesResponse> Execute(FindReportEmployeesRequest request)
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
            var table = Sql.Read(
                connection,
                "SELECT EMPID AS 'Employee Id',CONCAT(emp_fname,' ',emp_lname) AS Name FROM employee WHERE " + field + " LIKE @search",
                ("@search", "%" + (request.Search ?? string.Empty) + "%"));

            return Result<FindReportEmployeesResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
