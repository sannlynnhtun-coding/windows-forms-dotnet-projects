using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.GetBookCopyCountReport;

public sealed class GetBookCopyCountReportService(IDatabaseConnections connections)
{
    public Result<GetBookCopyCountReportResponse> Execute(GetBookCopyCountReportRequest request)
    {
        #region Get Book Copy Count Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(connection, "SELECT * FROM tblbooknumber");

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
