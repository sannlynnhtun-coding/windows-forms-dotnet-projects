using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Shared.EmploymentLookups;

public sealed class EmploymentLookupsGetDepartmentChoicesService(IDatabaseConnections connections)
{
    public Result<GetDepartmentChoicesResponse> GetDepartmentChoices(GetDepartmentChoicesRequest request)
    {
        #region Get Department Choices

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT Dep_Id,Dep_Name FROM Dep_Details ORDER BY Dep_Id");

            return Result<GetDepartmentChoicesResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetDepartmentChoicesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetDepartmentChoicesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
