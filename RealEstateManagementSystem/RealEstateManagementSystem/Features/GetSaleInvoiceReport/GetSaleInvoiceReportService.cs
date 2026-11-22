using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetSaleInvoiceReport;

public sealed class GetSaleInvoiceReportService(IDatabaseConnections connections)
{
    public Result<GetSaleInvoiceReportResponse> Execute(GetSaleInvoiceReportRequest request)
    {
        #region Get Sale Invoice Report

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var data = new DataSet();

            {
                var table = Sql.Read(connection, "SELECT * FROM SaleMaster WHERE SALEMASTERID=@id", ("@id", request.Id));

                table.TableName = "SaleMaster";

                data.Tables.Add(table);
            }

            {
                var table = Sql.Read(connection, "SELECT * FROM Company", ("@id", request.Id));

                table.TableName = "Company";

                data.Tables.Add(table);
            }

            {
                var table = Sql.Read(
                    connection,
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
