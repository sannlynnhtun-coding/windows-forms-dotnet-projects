using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Reports.InventoryReports;

public sealed class InventoryReportsGetStockIssueReportService(IDatabaseConnections connections)
{
    public Result<GetStockIssueReportResponse> GetStockIssueReport(GetStockIssueReportRequest request)
    {
        #region Validate input

        if (request.Period == "Range" && request.To.Date < request.From.Date)
            return Result<GetStockIssueReportResponse>.ValidationError("End date must follow start date.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var selection = request.Period switch
            {
                "All" => (Query: "SELECT * FROM tblStockOut AS S,  tblProductInfo AS P WHERE S.PROCODE=P.PROCODE  AND CATEGORY =@category AND PRONAME LIKE @search", Template: "stockoutCMD"),
                "Today" => (Query: "SELECT TRANSNUM, P.PROCODE AS [ProductCode],date(DATEOUT) AS [TransactionDate], (PRONAME ||' '|| PRODESC) AS [Product], (OUTQTY) AS [Quantity],PROPRICE as [Price], ((CASE WHEN abs(OUTQTY * PROPRICE - CAST(OUTQTY * PROPRICE AS INTEGER))=0.5 AND CAST(OUTQTY * PROPRICE AS INTEGER)%2=0 THEN CAST(OUTQTY * PROPRICE AS INTEGER) ELSE ROUND(OUTQTY * PROPRICE) END)) AS [TotalPrice]  FROM tblStockOut AS S,  tblProductInfo AS P  WHERE S.PROCODE=P.PROCODE  AND  date(DATEOUT)  = date('now','localtime')  AND CATEGORY =@category AND PRONAME LIKE @search", Template: "dailystockout"),
                "Weekly" => (Query: "SELECT TRANSNUM, P.PROCODE AS [ProductCode],date(DATEOUT) AS [TransactionDate], (PRONAME ||' '|| PRODESC) AS [Product], OUTQTY AS [Quantity],PROPRICE as [Price], ((CASE WHEN abs(OUTQTY * PROPRICE - CAST(OUTQTY * PROPRICE AS INTEGER))=0.5 AND CAST(OUTQTY * PROPRICE AS INTEGER)%2=0 THEN CAST(OUTQTY * PROPRICE AS INTEGER) ELSE ROUND(OUTQTY * PROPRICE) END)) AS [TotalPrice]   FROM tblStockOut AS S,  tblProductInfo AS P  WHERE S.PROCODE=P.PROCODE  AND  strftime('%m',DATEOUT) = strftime('%m','now','localtime') AND strftime('%U',DATEOUT) =  strftime('%U','now','localtime')  AND CATEGORY =@category AND PRONAME LIKE @search", Template: "weeklystockout"),
                "Monthly" => (Query: "SELECT TRANSNUM, P.PROCODE AS [ProductCode],date(DATEOUT) AS [TransactionDate], (PRONAME ||' '|| PRODESC) AS [Product], (OUTQTY) AS [Quantity],PROPRICE as [Price], ((CASE WHEN abs(OUTQTY * PROPRICE - CAST(OUTQTY * PROPRICE AS INTEGER))=0.5 AND CAST(OUTQTY * PROPRICE AS INTEGER)%2=0 THEN CAST(OUTQTY * PROPRICE AS INTEGER) ELSE ROUND(OUTQTY * PROPRICE) END)) AS [TotalPrice]   FROM tblStockOut AS S,  tblProductInfo AS P   WHERE S.PROCODE=P.PROCODE  AND strftime('%m',DATEOUT) = strftime('%m','now','localtime')  AND CATEGORY =@category AND PRONAME LIKE @search", Template: "monthlystockout"),
                "Range" => (Query: "SELECT P.PROCODE AS [ProductCode],date(DATEOUT) AS [TransactionDate], (PRONAME ||' '|| PRODESC) AS [Product],(PROPRICE) AS [Price],OUTQTY   AS [Quantity],(((CASE WHEN abs(OUTQTY * PROPRICE - CAST(OUTQTY * PROPRICE AS INTEGER))=0.5 AND CAST(OUTQTY * PROPRICE AS INTEGER)%2=0 THEN CAST(OUTQTY * PROPRICE AS INTEGER) ELSE ROUND(OUTQTY * PROPRICE) END))) AS [TotalPrice]  FROM tblStockOut AS S,  tblProductInfo AS P   WHERE S.PROCODE=P.PROCODE  AND  date(DATEOUT) BETWEEN date(@from) AND date(@to)  AND CATEGORY =@category AND PRONAME LIKE @search", Template: "stockoutasof"),
                _ => (Query: (string)null, Template: (string)null)
            };

            if (selection.Query is null)
                return Result<GetStockIssueReportResponse>.ValidationError("Choose a reporting period.");

            var table = connection.ReadTable(
                selection.Query,
                ("@category", request.Category),
                ("@search", "%" + request.Search + "%"),
                ("@from", request.From.Date),
                ("@to", request.To.Date));

            return Result<GetStockIssueReportResponse>.Success(new(table, selection.Template));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetStockIssueReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetStockIssueReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
