using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

public sealed class PlotReceiptsGetUnpaidPlotInstallmentsService(IDatabaseConnections connections)
{
    public Result<GetUnpaidPlotInstallmentsResponse> GetUnpaidPlotInstallments(GetUnpaidPlotInstallmentsRequest request)
    {
        #region Get Unpaid Plot Installments

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            return Result<GetUnpaidPlotInstallmentsResponse>.Success(
                new(
                connection.ReadTable(
                "SELECT INSTALLMENTNO FROM Installment WHERE PLOTSELLID=@id AND PAIDSTATUS='UNPAID' ORDER BY INSTALLMENTNO",
                ("@id", request.PlotId))));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetUnpaidPlotInstallmentsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetUnpaidPlotInstallmentsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
