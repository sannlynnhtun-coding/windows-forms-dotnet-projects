using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotSales;

public sealed class PlotSalesGetPlotInstallmentsService(IDatabaseConnections connections)
{
    public Result<GetPlotInstallmentsResponse> GetPlotInstallments(GetPlotInstallmentsRequest request)
    {
        #region Get Plot Installments

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = connection.ReadTable(
                "SELECT INSTALLMENTNO,INSTALLMENTDATE,INSTALLMENT,PAIDSTATUS FROM Installment WHERE PLOTSELLID=@plot ORDER BY INSTALLMENTNO",
                ("@plot", request.PlotId));

            return Result<GetPlotInstallmentsResponse>.Success(new(rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetPlotInstallmentsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPlotInstallmentsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
