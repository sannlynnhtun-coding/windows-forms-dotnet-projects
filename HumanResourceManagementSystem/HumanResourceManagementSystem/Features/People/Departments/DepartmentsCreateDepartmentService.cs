using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.Departments;

public sealed class DepartmentsCreateDepartmentService(IDatabaseConnections connections)
{
    public Result<CreateDepartmentResponse> CreateDepartment(CreateDepartmentRequest request)
    {
        #region Validate input

        if (request.DEPID.IsNullOrEmpty() || request.DepName.IsNullOrEmpty())
            return Result<CreateDepartmentResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO Dep_Details VALUES(@Dep_Id,@Dep_Name,@Dep_Head,@Dep_Description,'A')",
                ("@Dep_Id", request.DEPID),
                ("@Dep_Name", request.DepName),
                ("@Dep_Head", request.DepHead),
                ("@Dep_Description", request.DSC));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<CreateDepartmentResponse>.NotFoundError("Record not found.");

            return Result<CreateDepartmentResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<CreateDepartmentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateDepartmentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
