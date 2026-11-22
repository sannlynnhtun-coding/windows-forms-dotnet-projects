using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetNextPlotSaleNumber;

public sealed class GetNextPlotSaleNumberService(IDatabaseConnections connections)
{
    public Result<GetNextPlotSaleNumberResponse> Execute(GetNextPlotSaleNumberRequest request)
    {
        #region Get Next Plot Sale Number

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            return Result<GetNextPlotSaleNumberResponse>.Success(
                new(
                RecordNumbers.Next(
                connection,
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
