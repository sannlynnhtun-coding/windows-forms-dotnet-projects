using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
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
                "Daily Report" => "SELECT `STOCKRETURNNUMBER`,`NAME` AS 'Item', `RETURNDATE`, r.`QTY` as 'Quantity' FROM `tblstock_return` r,`tblitems` i WHERE r.`ITEMID`=i.`ITEMID` AND DATE(`RETURNDATE`)=CURDATE()",
                "Weekly Report" => "SELECT `STOCKRETURNNUMBER`,`NAME` AS 'Item', `RETURNDATE`, r.`QTY` as 'Quantity' FROM `tblstock_return` r,`tblitems` i WHERE r.`ITEMID`=i.`ITEMID` AND WEEKDAY(`RETURNDATE`) >=0 AND WEEKDAY(`RETURNDATE`) <=4",
                "Monthly Report" => "SELECT `STOCKRETURNNUMBER`,`NAME` AS 'Item', `RETURNDATE`, r.`QTY` as 'Quantity' FROM `tblstock_return` r,`tblitems` i WHERE r.`ITEMID`=i.`ITEMID` AND MONTH(`RETURNDATE`)=MONTH(CURDATE())",
                _ => null
            };

            if (query is null)
                return Result<GetReturnedStockReportResponse>.ValidationError("Choose a reporting period.");

            return Result<GetReturnedStockReportResponse>.Success(new(connection.ReadTable(query)));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
