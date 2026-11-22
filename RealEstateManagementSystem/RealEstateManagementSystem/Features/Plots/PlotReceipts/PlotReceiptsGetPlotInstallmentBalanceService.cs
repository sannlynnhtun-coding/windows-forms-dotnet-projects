using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

public sealed class PlotReceiptsGetPlotInstallmentBalanceService(IDatabaseConnections connections)
{
    public Result<GetPlotInstallmentBalanceResponse> GetPlotInstallmentBalance(GetPlotInstallmentBalanceRequest request)
    {
        #region Get Plot Installment Balance

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = connection.ReadTable(
                "SELECT INSTALLMENTDATE,INSTALLMENT FROM Installment WHERE PLOTSELLID=@plot AND INSTALLMENTNO=@number",
                ("@plot", request.PlotId),
                ("@number", request.Number));

            if (rows.Rows.Count == 0)
                return Result<GetPlotInstallmentBalanceResponse>.NotFoundError("Installment not found.");

            using var payments = connection.CreateSqlCommand(
                null,
                "SELECT SUM(AMOUNT) FROM Receipt WHERE PLOTSELLID=@plot AND INSTALLMENTNO=@number",
                ("@plot", request.PlotId),
                ("@number", request.Number));
            var value = payments.ExecuteScalar();
            int paid = value is null || value == DBNull.Value ? 0 : Convert.ToInt32(value), amount = Convert.ToInt32(
                rows.Rows[0]["INSTALLMENT"]);

            return Result<GetPlotInstallmentBalanceResponse>.Success(
                new(
                Convert.ToDateTime(rows.Rows[0]["INSTALLMENTDATE"]),
                amount,
                paid,
                amount - paid));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetPlotInstallmentBalanceResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPlotInstallmentBalanceResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
