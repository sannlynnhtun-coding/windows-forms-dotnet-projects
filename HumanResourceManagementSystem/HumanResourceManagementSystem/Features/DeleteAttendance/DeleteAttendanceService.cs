using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.DeleteAttendance;

public sealed class DeleteAttendanceService(IDatabaseConnections connections)
{
    public Result<DeleteAttendanceResponse> Execute(DeleteAttendanceRequest request)
    {
        #region Delete Attendance

        if (request.ATTID.IsNullOrEmpty())
            return Result<DeleteAttendanceResponse>.ValidationError("Complete the required fields.");

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "DELETE FROM Att_Details  WHERE (Att_Id = @att)",
                ("@att", request.ATTID));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<DeleteAttendanceResponse>.NotFoundError("Record not found.");

            return Result<DeleteAttendanceResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<DeleteAttendanceResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteAttendanceResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
