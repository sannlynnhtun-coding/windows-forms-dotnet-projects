using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

public sealed class PlotReceiptsGetPlotReceiptReportService(IDatabaseConnections connections)
{
    public Result<GetPlotReceiptReportResponse> GetPlotReceiptReport(GetPlotReceiptReportRequest request)
    {
        #region Get Plot Receipt Report

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var data = new DataSet();

            {
                var table = connection.ReadReportTable("SELECT * FROM Receipt WHERE RECEIPTID=@id", ("@id", request.Id));
                table.TableName = "Receipt";

                data.Tables.Add(table);
            }

            {
                var table = connection.ReadReportTable("SELECT * FROM Company", ("@id", request.Id));
                table.TableName = "Company";

                data.Tables.Add(table);
            }

            {
                var table = connection.ReadReportTable(
                    "SELECT p.PLOTNO,p.SURVEYNO FROM PlotSell p INNER JOIN Receipt r ON p.PLOTSELLID=r.PLOTSELLID WHERE r.RECEIPTID=@id",
                    ("@id", request.Id));
                table.TableName = "Plotdetail";

                data.Tables.Add(table);
            }

            return Result<GetPlotReceiptReportResponse>.Success(new(data));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetPlotReceiptReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPlotReceiptReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
