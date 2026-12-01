using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotSales;

public sealed class PlotSalesCalculatePlotSaleService()
{
    public Result<CalculatePlotSaleResponse> CalculatePlotSale(CalculatePlotSaleRequest request)
    {
        #region Calculate Plot Sale

        try
        {
            var result = PlotRules.Calculate(request.Size, request.Rate, request.Booking, request.Agreement);

            return result.IsSuccess ? Result<CalculatePlotSaleResponse>.Success(
                new(
                result.Data.Total,
                result.Data.Paid,
                result.Data.Balance)) : Result<CalculatePlotSaleResponse>.ValidationError(result.Message);
        }
        catch (Exception ex)
        {
            return Result<CalculatePlotSaleResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
