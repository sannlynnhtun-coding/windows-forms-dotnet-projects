using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Reports.InventoryReports;

public sealed class InventoryReportsGetProductCatalogReportService(IDatabaseConnections connections)
{
    public Result<GetProductCatalogReportResponse> GetProductCatalogReport(GetProductCatalogReportRequest request)
    {
        #region Validate input

        if (request.Period == "Range" && request.To.Date < request.From.Date)
            return Result<GetProductCatalogReportResponse>.ValidationError("End date must follow start date.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var selection = request.Period switch
            {
                "All" => (Query: "SELECT *  FROM  tblProductInfo WHERE   CATEGORY =@category AND PRONAME LIKE @search", Template: "listofproducts"),
                _ => (Query: (string)null, Template: (string)null)
            };

            if (selection.Query is null)
                return Result<GetProductCatalogReportResponse>.ValidationError("Choose a reporting period.");

            var table = connection.ReadTable(
                selection.Query,
                ("@category", request.Category),
                ("@search", "%" + request.Search + "%"),
                ("@from", request.From.Date),
                ("@to", request.To.Date));

            return Result<GetProductCatalogReportResponse>.Success(new(table, selection.Template));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetProductCatalogReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetProductCatalogReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
