using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.DeleteDepartment;

public sealed class DeleteDepartmentService(IDatabaseConnections connections)
{
    public Result<DeleteDepartmentResponse> Execute(DeleteDepartmentRequest request)
    {
        #region Validate input

        if (request.DEPID.IsNullOrEmpty())
            return Result<DeleteDepartmentResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "DELETE FROM Dep_Details  WHERE (Dep_Id = @Dep_Id)",
                ("@Dep_Id", request.DEPID));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<DeleteDepartmentResponse>.NotFoundError("Record not found.");

            return Result<DeleteDepartmentResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<DeleteDepartmentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteDepartmentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
