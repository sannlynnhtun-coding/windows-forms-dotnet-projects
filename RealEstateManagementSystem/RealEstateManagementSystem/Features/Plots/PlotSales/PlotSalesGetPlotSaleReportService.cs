using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotSales;

public sealed class PlotSalesGetPlotSaleReportService(IDatabaseConnections connections)
{
    public Result<GetPlotSaleReportResponse> GetPlotSaleReport(GetPlotSaleReportRequest request)
    {
        #region Get Plot Sale Report

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var data = new DataSet();

            {
                var table = connection.ReadTable("SELECT * FROM PlotSell WHERE PLOTSELLID=@id", ("@id", request.Id));
                table.TableName = "PlotSell";

                data.Tables.Add(table);
            }

            {
                var table = connection.ReadTable("SELECT * FROM Company", ("@id", request.Id));
                table.TableName = "Company";

                data.Tables.Add(table);
            }

            {
                var table = connection.ReadTable(
                    "SELECT INSTALLMENTNO,INSTALLMENTDATE,INSTALLMENT FROM Installment WHERE PLOTSELLID=@id",
                    ("@id", request.Id));
                table.TableName = "Installment";

                data.Tables.Add(table);
            }

            return Result<GetPlotSaleReportResponse>.Success(new(data));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetPlotSaleReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPlotSaleReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
