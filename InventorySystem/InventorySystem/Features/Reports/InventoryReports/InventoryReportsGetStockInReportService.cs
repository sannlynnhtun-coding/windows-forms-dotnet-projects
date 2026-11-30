using Shared;
using System;
using System.Data;
using System.Linq;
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
                "Daily Report" => "SELECT i.`ITEMID`, `NAME`, `DESCRIPTION`, `TYPE`, `PRICE`,so.`QTY`, `UNIT`,TRANSACTIONDATE FROM `tblitems` i ,`tblstock_in_out` so WHERE  i.`ITEMID`=so.`ITEMID` AND `REMARKS`='StockIn' AND DATE(`TRANSACTIONDATE`)=date('now','localtime')",
                "Weekly Report" => "SELECT i.`ITEMID`, `NAME`, `DESCRIPTION`, `TYPE`, `PRICE`,so.`QTY`, `UNIT`,TRANSACTIONDATE FROM `tblitems` i ,`tblstock_in_out` so WHERE  i.`ITEMID`=so.`ITEMID` AND `REMARKS`='StockIn' AND strftime('%w',`TRANSACTIONDATE`) BETWEEN '1' AND '5'",
                "Monthly Report" => "SELECT i.`ITEMID`, `NAME`, `DESCRIPTION`, `TYPE`, `PRICE`,so.`QTY`, `UNIT`,TRANSACTIONDATE FROM `tblitems` i ,`tblstock_in_out` so WHERE  i.`ITEMID`=so.`ITEMID` AND `REMARKS`='StockIn' AND strftime('%m',`TRANSACTIONDATE`)=strftime('%m','now','localtime')",
                _ => null
            };

            if (query is null)
                return Result<GetStockInReportResponse>.ValidationError("Choose a reporting period.");

            return Result<GetStockInReportResponse>.Success(new(connection.ReadTable(query)));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
