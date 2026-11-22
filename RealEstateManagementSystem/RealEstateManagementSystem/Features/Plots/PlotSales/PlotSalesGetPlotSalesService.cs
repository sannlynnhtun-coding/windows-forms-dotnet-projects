using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotSales;

public sealed class PlotSalesGetPlotSalesService(IDatabaseConnections connections)
{
    public Result<GetPlotSalesResponse> GetPlotSales(GetPlotSalesRequest request)
    {
        #region Validate input

        if (request.UseDateRange && request.To.Date < request.From.Date)
            return Result<GetPlotSalesResponse>.ValidationError("End date must follow start date.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            string query = "SELECT PLOTSELLID,PLOTSELLDATE,CUSTOMERNAME,PLOTNO,SURVEYNO,PLOTSIZE,RATE,TOTALAMOUNT,BOOKINGAMOUNT,AGREEMENTAMOUNT,TOTALPAIDAMOUNT,BALANCEAMOUNT FROM PlotSell";

            if (request.UseDateRange)
                query += " WHERE PLOTSELLDATE>=@from AND PLOTSELLDATE<@to";

            query += " ORDER BY PLOTSELLDATE";

            return Result<GetPlotSalesResponse>.Success(
                new(
                connection.ReadTable(
                query,
                ("@from", request.From.Date),
                ("@to", request.To.Date.AddDays(1)))));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetPlotSalesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPlotSalesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
