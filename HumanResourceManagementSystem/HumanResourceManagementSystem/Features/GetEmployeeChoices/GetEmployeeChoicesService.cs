using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.GetEmployeeChoices;

public sealed class GetEmployeeChoicesService(IDatabaseConnections connections)
{
    public Result<GetEmployeeChoicesResponse> Execute(GetEmployeeChoicesRequest request)
    {
        #region Get Employee Choices

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(connection, "SELECT Emp_Id,Full_Name FROM Emp_Details ORDER BY Emp_Id");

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
