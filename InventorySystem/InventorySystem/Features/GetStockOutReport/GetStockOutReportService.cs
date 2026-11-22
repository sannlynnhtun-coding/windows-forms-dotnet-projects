using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.GetStockOutReport;

public sealed class GetStockOutReportService(IDatabaseConnections connections)
{
    public Result<GetStockOutReportResponse> Execute(GetStockOutReportRequest request)
    {
        #region Get Stock Out Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string query = request.Period switch
            {
                "Daily Report" => "SELECT  `TRANSACTIONNUMBER` , concat(`FIRSTNAME`,' ', `LASTNAME`) as 'Customer',    `NAME` AS  'Item', io.`QTY` ,  `TOTALPRICE` ,  `TRANSACTIONDATE`  FROM  `tblitems` i,  `tblstock_in_out` io,`tblperson` p WHERE i.`ITEMID` = io.`ITEMID` AND io.`SUPLIERCUSTOMERID`=p.`SUPLIERCUSTOMERID` AND REMARKS ='StockOut' AND DATE(`TRANSACTIONDATE`)=CURDATE()",
                "Weekly Report" => "SELECT  `TRANSACTIONNUMBER` , concat(`FIRSTNAME`,' ', `LASTNAME`) as 'Customer',    `NAME` AS  'Item', io.`QTY` ,  `TOTALPRICE` ,  `TRANSACTIONDATE`  FROM  `tblitems` i,  `tblstock_in_out` io,`tblperson` p WHERE i.`ITEMID` = io.`ITEMID` AND io.`SUPLIERCUSTOMERID`=p.`SUPLIERCUSTOMERID` AND REMARKS ='StockOut' AND WEEKDAY(`TRANSACTIONDATE`) >=0 AND WEEKDAY(`TRANSACTIONDATE`) <=4",
                "Monthly Report" => "SELECT  `TRANSACTIONNUMBER` , concat(`FIRSTNAME`,' ', `LASTNAME`) as 'Customer',    `NAME` AS  'Item', io.`QTY` ,  `TOTALPRICE` ,  `TRANSACTIONDATE`  FROM  `tblitems` i,  `tblstock_in_out` io,`tblperson` p WHERE i.`ITEMID` = io.`ITEMID` AND io.`SUPLIERCUSTOMERID`=p.`SUPLIERCUSTOMERID` AND REMARKS ='StockOut' AND MONTH(`TRANSACTIONDATE`)=MONTH(CURDATE())",
                _ => null
            };

            if (query is null)
                return Result<GetStockOutReportResponse>.ValidationError("Choose a reporting period.");

            return Result<GetStockOutReportResponse>.Success(new(Sql.Read(connection, query)));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
