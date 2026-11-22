using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Shared.EmploymentLookups;

public sealed class EmploymentLookupsGetEmployeeChoicesService(IDatabaseConnections connections)
{
    public Result<GetEmployeeChoicesResponse> GetEmployeeChoices(GetEmployeeChoicesRequest request)
    {
        #region Get Employee Choices

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT Emp_Id,Full_Name FROM Emp_Details ORDER BY Emp_Id");

            return Result<GetEmployeeChoicesResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetEmployeeChoicesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEmployeeChoicesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
