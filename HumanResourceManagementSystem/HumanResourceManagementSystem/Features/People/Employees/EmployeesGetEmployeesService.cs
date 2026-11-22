using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.Employees;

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
                "SELECT  Emp_Details.Emp_Id, Dep_Details.Dep_Name, Emp_Details.NIC, Emp_Details.First_Name, Emp_Details.Last_Name, Emp_Details.Full_Name, Emp_Details.Sex,  Emp_Details.Age, Emp_Details.D_O_Birth, Emp_Details.Address, Emp_Details.City, Emp_Details.Country, Emp_Details.Business_Number, Emp_Details.Home_Number,Emp_Details.Basic_sal,Emp_Details.Designation FROM  Emp_Details INNER JOIN Dep_Details ON Emp_Details.Dep_Id = Dep_Details.Dep_Id");

            return Result<GetEmployeesResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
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
