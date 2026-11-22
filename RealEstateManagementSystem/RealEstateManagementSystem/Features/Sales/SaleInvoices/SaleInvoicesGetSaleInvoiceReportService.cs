using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Sales.SaleInvoices;

public sealed class SaleInvoicesGetSaleInvoiceReportService(IDatabaseConnections connections)
{
    public Result<GetSaleInvoiceReportResponse> GetSaleInvoiceReport(GetSaleInvoiceReportRequest request)
    {
        #region Get Sale Invoice Report

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var data = new DataSet();

            {
                var table = connection.ReadTable("SELECT * FROM SaleMaster WHERE SALEMASTERID=@id", ("@id", request.Id));
                table.TableName = "SaleMaster";

                data.Tables.Add(table);
            }

            {
                var table = connection.ReadTable("SELECT * FROM Company", ("@id", request.Id));
                table.TableName = "Company";

                data.Tables.Add(table);
            }

            {
                var table = connection.ReadTable(
                    "SELECT * FROM SaleDetail WHERE SALEMASTERID=@id ORDER BY SLNO",
                    ("@id", request.Id));
                table.TableName = "SaleDetail";

                data.Tables.Add(table);
            }

            return Result<GetSaleInvoiceReportResponse>.Success(new(data));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetSaleInvoiceReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetSaleInvoiceReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
