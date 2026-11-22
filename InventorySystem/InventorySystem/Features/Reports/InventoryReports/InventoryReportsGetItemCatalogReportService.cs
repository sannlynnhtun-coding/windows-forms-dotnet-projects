using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.Reports.InventoryReports;

public sealed class InventoryReportsGetItemCatalogReportService(IDatabaseConnections connections)
{
    public Result<GetItemCatalogReportResponse> GetItemCatalogReport(GetItemCatalogReportRequest request)
    {
        #region Get Item Catalog Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT * FROM `tblitems`");

            return Result<GetItemCatalogReportResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetItemCatalogReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetItemCatalogReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
