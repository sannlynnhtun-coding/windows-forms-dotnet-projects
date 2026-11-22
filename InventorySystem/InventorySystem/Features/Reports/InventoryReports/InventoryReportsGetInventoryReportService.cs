using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.Reports.InventoryReports;

public sealed class InventoryReportsGetInventoryReportService(IDatabaseConnections connections)
{
    public Result<GetInventoryReportResponse> GetInventoryReport(GetInventoryReportRequest request)
    {
        #region Get Inventory Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT  `NAME` ,  `DESCRIPTION` ,  `TYPE` , i.`QTY` AS  'Stock-In',  `UNIT` , o.`QTY` AS  'Stock-Out',  `TRANSACTIONDATE` ,  `REMARKS` FROM  `tblitems` i LEFT JOIN  `tblstock_in_out` o ON i.`ITEMID` = o.`ITEMID`  AND REMARKS =  'StockOut' and TRANSACTIONDATE between @from and @to",
                ("@from", request.From.Date),
                ("@to", request.To.Date));

            return Result<GetInventoryReportResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetInventoryReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetInventoryReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
