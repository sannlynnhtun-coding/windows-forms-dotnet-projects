using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.Departments;

public sealed class DepartmentsUpdateDepartmentService(IDatabaseConnections connections)
{
    public Result<UpdateDepartmentResponse> UpdateDepartment(UpdateDepartmentRequest request)
    {
        #region Validate input

        if (request.DEPID.IsNullOrEmpty() || request.DepName.IsNullOrEmpty())
            return Result<UpdateDepartmentResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE Dep_Details SET Dep_Name = @Dep_Name,Dep_Head=@Dep_Head,Dep_Description=@Dep_Description WHERE (Dep_Id = @Dep_Id)",
                ("@Dep_Id", request.DEPID),
                ("@Dep_Name", request.DepName),
                ("@Dep_Head", request.DepHead),
                ("@Dep_Description", request.DSC));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<UpdateDepartmentResponse>.NotFoundError("Record not found.");

            return Result<UpdateDepartmentResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<UpdateDepartmentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateDepartmentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
