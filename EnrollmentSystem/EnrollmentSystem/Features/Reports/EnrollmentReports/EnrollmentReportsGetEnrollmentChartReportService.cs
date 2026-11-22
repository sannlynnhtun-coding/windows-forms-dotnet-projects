using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Reports.EnrollmentReports;

public sealed class EnrollmentReportsGetEnrollmentChartReportService(IDatabaseConnections connections)
{
    public Result<GetEnrollmentChartReportResponse> GetEnrollmentChartReport(GetEnrollmentChartReportRequest request)
    {
        #region Get Enrollment Chart Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT CONCAT(FNAME,' ',LNAME,' ',MNAME) AS 'FULL NAME',AY,YR,SEX,HOME_ADD FROM tblstudent s JOIN schoolyr sy ON s.IDNO=sy.IDNO");

            return Result<GetEnrollmentChartReportResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetEnrollmentChartReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEnrollmentChartReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
