using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotLedger;

public sealed class PlotLedgerGetPlotLedgerService(IDatabaseConnections connections)
{
    public Result<GetPlotLedgerResponse> GetPlotLedger(GetPlotLedgerRequest request)
    {
        #region Get Plot Ledger

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = connection.ReadTable(
                "SELECT VOUCHERDATE,VOUCHERTYPE,VOUCHERNO,DEBIT,CREDIT,BAL FROM Ledger WHERE PLOTSELLID=@plot ORDER BY ID",
                ("@plot", request.PlotId));

            return Result<GetPlotLedgerResponse>.Success(new(rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetPlotLedgerResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPlotLedgerResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
