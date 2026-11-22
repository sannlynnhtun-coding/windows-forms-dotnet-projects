using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.GetAttendanceDetails;

public sealed class GetAttendanceDetailsService(IDatabaseConnections connections)
{
    public Result<GetAttendanceDetailsResponse> Execute(GetAttendanceDetailsRequest request)
    {
        #region Get Attendance Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT Emp_Details.Full_Name,Emp_Details.Emp_Id,Att_Details.Att_Id, Att_Details.Emp_Id,Att_Details.Date_Time,Att_Details.Status  FROM  Att_Details INNER JOIN  Emp_Details ON Att_Details.Emp_Id = Emp_Details.Emp_Id  WHERE  Emp_Details.Emp_Id = @value0",
                ("@value0", request.Search));

            if (table.Rows.Count == 0)
                return Result<GetAttendanceDetailsResponse>.NotFoundError("No matching record.");

            return Result<GetAttendanceDetailsResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetAttendanceDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetAttendanceDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
