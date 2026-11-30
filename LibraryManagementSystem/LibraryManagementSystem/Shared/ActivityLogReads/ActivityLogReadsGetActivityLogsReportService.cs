using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Shared.ActivityLogReads;

public sealed class ActivityLogReadsGetActivityLogsReportService(IDatabaseConnections connections)
{
    public Result<GetActivityLogsReportResponse> GetActivityLogsReport(GetActivityLogsReportRequest request)
    {
        #region Get Activity Logs Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT Fullname,User_name,UserRole,LogDate,LogMode FROM tbllogs l JOIN tbluser u ON l.UserId=u.UserId");

            return Result<GetActivityLogsReportResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetActivityLogsReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetActivityLogsReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
