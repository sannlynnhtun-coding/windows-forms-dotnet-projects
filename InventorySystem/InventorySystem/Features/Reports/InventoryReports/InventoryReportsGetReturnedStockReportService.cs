using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Reports.InventoryReports;

public sealed class InventoryReportsGetReturnedStockReportService(IDatabaseConnections connections)
{
    public Result<GetReturnedStockReportResponse> GetReturnedStockReport(GetReturnedStockReportRequest request)
    {
        #region Get Returned Stock Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string query = request.Period switch
            {
                "Daily Report" => "SELECT `STOCKRETURNNUMBER`,`NAME` AS 'Item', `RETURNDATE`, r.`QTY` as 'Quantity' FROM `tblstock_return` r,`tblitems` i WHERE r.`ITEMID`=i.`ITEMID` AND DATE(`RETURNDATE`)=date('now','localtime')",
                "Weekly Report" => "SELECT `STOCKRETURNNUMBER`,`NAME` AS 'Item', `RETURNDATE`, r.`QTY` as 'Quantity' FROM `tblstock_return` r,`tblitems` i WHERE r.`ITEMID`=i.`ITEMID` AND strftime('%w',`RETURNDATE`) BETWEEN '1' AND '5'",
                "Monthly Report" => "SELECT `STOCKRETURNNUMBER`,`NAME` AS 'Item', `RETURNDATE`, r.`QTY` as 'Quantity' FROM `tblstock_return` r,`tblitems` i WHERE r.`ITEMID`=i.`ITEMID` AND strftime('%m',`RETURNDATE`)=strftime('%m','now','localtime')",
                _ => null
            };

            if (query is null)
                return Result<GetReturnedStockReportResponse>.ValidationError("Choose a reporting period.");

            return Result<GetReturnedStockReportResponse>.Success(new(connection.ReadTable(query)));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetReturnedStockReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetReturnedStockReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
