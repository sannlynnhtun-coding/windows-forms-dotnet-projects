using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Reports.InventoryReports;

public sealed class InventoryReportsGetStockReceiptReportService(IDatabaseConnections connections)
{
    public Result<GetStockReceiptReportResponse> GetStockReceiptReport(GetStockReceiptReportRequest request)
    {
        #region Validate input

        if (request.Period == "Range" && request.To.Date < request.From.Date)
            return Result<GetStockReceiptReportResponse>.ValidationError("End date must follow start date.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var selection = request.Period switch
            {
                "All" => (Query: "SELECT *  FROM tblStockIn AS S, tblProductInfo AS P WHERE S.PROCODE=P.PROCODE AND CATEGORY =@category AND PRONAME LIKE @search", Template: "stockinCMD"),
                "Today" => (Query: "SELECT P.PROCODE AS [ProductCode],DATEVALUE(DATERECEIVED) AS [ReceivedDate], (PRONAME + ' ' + PRODESC) AS [Product],(PROPRICE) AS [Price],RECEIVEDQTY  AS [Quantity],(ROUND(RECEIVEDQTY * PROPRICE)) AS [TotalPrice]  FROM tblStockIn AS S,  tblProductInfo AS P  WHERE S.PROCODE=P.PROCODE AND DATEVALUE(DATERECEIVED) = DATEVALUE(NOW()) AND PRODESC LIKE @search AND PRONAME LIKE @search", Template: "dailystockin"),
                "Weekly" => (Query: "SELECT P.PROCODE AS [ProductCode],DATEVALUE(DATERECEIVED) AS [ReceivedDate], (PRONAME + ' ' + PRODESC) AS [Product],PROPRICE AS [Price],RECEIVEDQTY  AS [Quantity],(ROUND(RECEIVEDQTY * PROPRICE)) AS [TotalPrice]  FROM tblStockIn AS S,  tblProductInfo AS P  WHERE S.PROCODE=P.PROCODE AND MONTH(DATERECEIVED) = MONTH(NOW()) AND DATEPART('ww',DATEVALUE(DATERECEIVED)) =  DATEPART('ww',DATEVALUE(NOW())) AND PRODESC LIKE @search AND PRONAME LIKE @search", Template: "weeklystockins"),
                "Monthly" => (Query: "SELECT P.PROCODE AS [ProductCode],DATEVALUE(DATERECEIVED) AS [ReceivedDate], (PRONAME + ' ' + PRODESC) AS [Product],PROPRICE,RECEIVEDQTY  AS [Quantity],(ROUND(RECEIVEDQTY * PROPRICE)) AS [TotalPrice]  FROM tblStockIn AS S,  tblProductInfo AS P  WHERE S.PROCODE=P.PROCODE AND MONTH(DATERECEIVED) = MONTH(NOW()) AND PRODESC LIKE @search AND PRONAME LIKE @search", Template: "monthlystockin"),
                "Range" => (Query: "SELECT  P.PROCODE AS [ProductCode],DATEVALUE(DATERECEIVED) AS [ReceivedDate], (PRONAME + ' ' + PRODESC) AS [Product],(PROPRICE) AS [Price],RECEIVEDQTY  AS [Quantity],((ROUND(RECEIVEDQTY * PROPRICE)) ) AS [TotalPrice]  FROM tblStockIn AS S,  tblProductInfo AS P  WHERE S.PROCODE=P.PROCODE AND DATEVALUE(DATERECEIVED) BETWEEN @from AND @to  AND PRODESC LIKE @search AND PRONAME LIKE @search", Template: "stockinasof"),
                _ => (Query: (string)null, Template: (string)null)
            };

            if (selection.Query is null)
                return Result<GetStockReceiptReportResponse>.ValidationError("Choose a reporting period.");

            var table = connection.ReadTable(
                selection.Query,
                ("@category", request.Category),
                ("@search", "%" + request.Search + "%"),
                ("@from", request.From.Date),
                ("@to", request.To.Date));

            return Result<GetStockReceiptReportResponse>.Success(new(table, selection.Template));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetStockReceiptReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetStockReceiptReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
