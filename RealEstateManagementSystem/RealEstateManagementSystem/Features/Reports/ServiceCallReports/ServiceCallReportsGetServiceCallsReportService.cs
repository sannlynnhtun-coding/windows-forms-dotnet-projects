using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Reports.ServiceCallReports;

public sealed class ServiceCallReportsGetServiceCallsReportService(IDatabaseConnections connections)
{
    public Result<GetServiceCallsReportResponse> GetServiceCallsReport(GetServiceCallsReportRequest request)
    {
        #region Get Calls Report

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var table = connection.ReadTable(
                "SELECT c.CALLID,c.ACCOUNTNAME,a.ADDRESS,c.PHONENO AS PHONE,c.ITEMNAME,c.PROBLEM,c.EMPLOYEENAME,c.VISITDATE,c.CALLTIME AS VISITTIME,c.CALLSTATUS,c.NOTES AS PROBLEMFOUND FROM CallRecorder c LEFT JOIN Account a ON c.ACCOUNTID=a.ACCOUNTID");

            return Result<GetServiceCallsReportResponse>.Success(new(table));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetServiceCallsReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetServiceCallsReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
