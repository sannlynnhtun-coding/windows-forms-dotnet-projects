using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Reports.InventoryReports;

public sealed class InventoryReportsGetStockOutReportService(IDatabaseConnections connections)
{
    public Result<GetStockOutReportResponse> GetStockOutReport(GetStockOutReportRequest request)
    {
        #region Get Stock Out Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string query = request.Period switch
            {
                "Daily Report" => "SELECT  `TRANSACTIONNUMBER` , (`FIRSTNAME` || ' ' || `LASTNAME`) as 'Customer',    `NAME` AS  'Item', io.`QTY` ,  `TOTALPRICE` ,  `TRANSACTIONDATE`  FROM  `tblitems` i,  `tblstock_in_out` io,`tblperson` p WHERE i.`ITEMID` = io.`ITEMID` AND io.`SUPLIERCUSTOMERID`=p.`SUPLIERCUSTOMERID` AND REMARKS ='StockOut' AND DATE(`TRANSACTIONDATE`)=date('now','localtime')",
                "Weekly Report" => "SELECT  `TRANSACTIONNUMBER` , (`FIRSTNAME` || ' ' || `LASTNAME`) as 'Customer',    `NAME` AS  'Item', io.`QTY` ,  `TOTALPRICE` ,  `TRANSACTIONDATE`  FROM  `tblitems` i,  `tblstock_in_out` io,`tblperson` p WHERE i.`ITEMID` = io.`ITEMID` AND io.`SUPLIERCUSTOMERID`=p.`SUPLIERCUSTOMERID` AND REMARKS ='StockOut' AND strftime('%w',`TRANSACTIONDATE`) BETWEEN '1' AND '5'",
                "Monthly Report" => "SELECT  `TRANSACTIONNUMBER` , (`FIRSTNAME` || ' ' || `LASTNAME`) as 'Customer',    `NAME` AS  'Item', io.`QTY` ,  `TOTALPRICE` ,  `TRANSACTIONDATE`  FROM  `tblitems` i,  `tblstock_in_out` io,`tblperson` p WHERE i.`ITEMID` = io.`ITEMID` AND io.`SUPLIERCUSTOMERID`=p.`SUPLIERCUSTOMERID` AND REMARKS ='StockOut' AND strftime('%m',`TRANSACTIONDATE`)=strftime('%m','now','localtime')",
                _ => null
            };

            if (query is null)
                return Result<GetStockOutReportResponse>.ValidationError("Choose a reporting period.");

            return Result<GetStockOutReportResponse>.Success(new(connection.ReadTable(query)));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetStockOutReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetStockOutReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
