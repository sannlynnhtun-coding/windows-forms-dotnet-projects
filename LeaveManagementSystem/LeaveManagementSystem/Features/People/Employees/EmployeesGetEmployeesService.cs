using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.People.Employees;

public sealed class EmployeesGetEmployeesService(IDatabaseConnections connections)
{
    public Result<GetEmployeesResponse> GetEmployees(GetEmployeesRequest request)
    {
        #region Get Employees

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT EMPID AS 'Employee Id',emp_fname AS 'First Name',emp_lname AS 'Last Name',emp_mname AS 'Middle Name',ROUND(((DATEDIFF(NOW(),birth_date)/12)/31)) AS Age,emp_sex AS Gender,status AS Status,address AS ADDRESS,contact AS CONTACT FROM employee WHERE EMPID LIKE @search OR emp_fname LIKE @search OR emp_lname LIKE @search",
                ("@search", "%" + (request.Search ?? string.Empty) + "%"));

            return Result<GetEmployeesResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetEmployeesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEmployeesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
