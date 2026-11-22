using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotSales;

public sealed class PlotSalesGetNextPlotSaleNumberService(IDatabaseConnections connections)
{
    public Result<GetNextPlotSaleNumberResponse> GetNextPlotSaleNumber(GetNextPlotSaleNumberRequest request)
    {
        #region Get Next Plot Sale Number

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            return Result<GetNextPlotSaleNumberResponse>.Success(
                new(
                connection.NextRecordNumber(
                null,
                "PlotSell",
                "PLOTSELLID")));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetNextPlotSaleNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextPlotSaleNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
