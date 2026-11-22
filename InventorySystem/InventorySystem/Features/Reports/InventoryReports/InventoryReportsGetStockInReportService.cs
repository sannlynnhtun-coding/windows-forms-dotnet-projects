using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.Reports.InventoryReports;

public sealed class InventoryReportsGetStockInReportService(IDatabaseConnections connections)
{
    public Result<GetStockInReportResponse> GetStockInReport(GetStockInReportRequest request)
    {
        #region Get Stock In Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string query = request.Period switch
            {
                "Daily Report" => "SELECT i.`ITEMID`, `NAME`, `DESCRIPTION`, `TYPE`, `PRICE`,so.`QTY`, `UNIT`,TRANSACTIONDATE FROM `tblitems` i ,`tblstock_in_out` so WHERE  i.`ITEMID`=so.`ITEMID` AND `REMARKS`='StockIn' AND DATE(`TRANSACTIONDATE`)=CURDATE()",
                "Weekly Report" => "SELECT i.`ITEMID`, `NAME`, `DESCRIPTION`, `TYPE`, `PRICE`,so.`QTY`, `UNIT`,TRANSACTIONDATE FROM `tblitems` i ,`tblstock_in_out` so WHERE  i.`ITEMID`=so.`ITEMID` AND `REMARKS`='StockIn' AND WEEKDAY(`TRANSACTIONDATE`) >=0 AND WEEKDAY(`TRANSACTIONDATE`) <=4",
                "Monthly Report" => "SELECT i.`ITEMID`, `NAME`, `DESCRIPTION`, `TYPE`, `PRICE`,so.`QTY`, `UNIT`,TRANSACTIONDATE FROM `tblitems` i ,`tblstock_in_out` so WHERE  i.`ITEMID`=so.`ITEMID` AND `REMARKS`='StockIn' AND MONTH(`TRANSACTIONDATE`)=MONTH(CURDATE())",
                _ => null
            };

            if (query is null)
                return Result<GetStockInReportResponse>.ValidationError("Choose a reporting period.");

            return Result<GetStockInReportResponse>.Success(new(connection.ReadTable(query)));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetStockInReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetStockInReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
