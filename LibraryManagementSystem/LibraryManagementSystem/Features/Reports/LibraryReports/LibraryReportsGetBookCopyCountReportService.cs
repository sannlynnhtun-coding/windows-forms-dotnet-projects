using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Reports.LibraryReports;

public sealed class LibraryReportsGetBookCopyCountReportService(IDatabaseConnections connections)
{
    public Result<GetBookCopyCountReportResponse> GetBookCopyCountReport(GetBookCopyCountReportRequest request)
    {
        #region Get Book Copy Count Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT * FROM tblbooknumber");

            return Result<GetBookCopyCountReportResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetBookCopyCountReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetBookCopyCountReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
