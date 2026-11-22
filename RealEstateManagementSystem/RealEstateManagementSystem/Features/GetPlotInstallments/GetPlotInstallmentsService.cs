using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetPlotInstallments;

public sealed class GetPlotInstallmentsService(IDatabaseConnections connections)
{
    public Result<GetPlotInstallmentsResponse> Execute(GetPlotInstallmentsRequest request)
    {
        #region Get Plot Installments

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = Sql.Read(
                connection,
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
