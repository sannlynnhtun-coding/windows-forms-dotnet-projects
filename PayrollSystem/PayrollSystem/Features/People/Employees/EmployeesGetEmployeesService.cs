using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.People.Employees;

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
                "SELECT emp_code AS CODE, CONCAT(emp_fname,' ',emp_lname,' ',emp_mname) AS NAME, emp_age AS AGE, emp_sex AS GENDER, status AS STATUS, address AS ADDRESS, contact AS CONTACT FROM employee WHERE emp_code LIKE @search OR emp_fname LIKE @search OR emp_lname LIKE @search",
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
