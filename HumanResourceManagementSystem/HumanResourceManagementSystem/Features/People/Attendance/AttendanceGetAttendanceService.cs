using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.Attendance;

public sealed class AttendanceGetAttendanceService(IDatabaseConnections connections)
{
    public Result<GetAttendanceResponse> GetAttendance(GetAttendanceRequest request)
    {
        #region Get Attendance

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT Att_Details.Att_Id,Emp_Details.Full_Name,Att_Details.Date_Time,Att_Details.Status  FROM  Att_Details INNER JOIN  Emp_Details ON Att_Details.Emp_Id = Emp_Details.Emp_Id");

            return Result<GetAttendanceResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetAttendanceResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetAttendanceResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
