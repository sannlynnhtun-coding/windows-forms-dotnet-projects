using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

public sealed class PlotReceiptsGetPlotReceiptsService(IDatabaseConnections connections)
{
    public Result<GetPlotReceiptsResponse> GetPlotReceipts(GetPlotReceiptsRequest request)
    {
        #region Validate input

        if (request.UseDateRange && request.To.Date < request.From.Date)
            return Result<GetPlotReceiptsResponse>.ValidationError("End date must follow start date.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            string query = "SELECT RECEIPTID,RECEIPTDATE,CUSTOMERNAME,PAYMENTMODE,CHEQUEDATE,CHEQUENO,INSTALLMENTNO,INSTALLMENTDATE,AMOUNT FROM Receipt";

            if (request.UseDateRange)
                query += " WHERE RECEIPTDATE>=@from AND RECEIPTDATE<@to";

            query += " ORDER BY RECEIPTDATE";

            return Result<GetPlotReceiptsResponse>.Success(
                new(
                connection.ReadTable(
                query,
                ("@from", request.From.Date),
                ("@to", request.To.Date.AddDays(1)))));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetPlotReceiptsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPlotReceiptsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
