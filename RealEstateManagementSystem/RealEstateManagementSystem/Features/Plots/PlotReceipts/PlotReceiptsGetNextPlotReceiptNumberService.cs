using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

public sealed class PlotReceiptsGetNextPlotReceiptNumberService(IDatabaseConnections connections)
{
    public Result<GetNextPlotReceiptNumberResponse> GetNextPlotReceiptNumber(GetNextPlotReceiptNumberRequest request)
    {
        #region Get Next Plot Receipt Number

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            return Result<GetNextPlotReceiptNumberResponse>.Success(
                new(
                connection.NextRecordNumber(
                null,
                "Receipt",
                "RECEIPTID")));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetNextPlotReceiptNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextPlotReceiptNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
