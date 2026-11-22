using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Plots.PlotSales;

public sealed class PlotSalesAddPlotInstallmentService()
{
    public Result<AddPlotInstallmentResponse> AddPlotInstallment(AddPlotInstallmentRequest request)
    {
        #region Validate input

        if (request.Existing is null)
            return Result<AddPlotInstallmentResponse>.ValidationError("Installment schedule is missing.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            if (!int.TryParse(request.Amount, out int amount) || amount <= 0)
                return Result<AddPlotInstallmentResponse>.ValidationError("Enter a positive whole installment amount.");

            int total = checked(request.Existing.Sum(x => x.Amount) + amount);

            if (total > request.Balance)
                return Result<AddPlotInstallmentResponse>.ValidationError("Installments exceed the balance.");

            int number = request.Existing.Count == 0 ? 1 : checked(request.Existing.Max(x => x.Number) + 1);

            return Result<AddPlotInstallmentResponse>.Success(
                new(
                number,
                amount,
                request.Date,
                total,
                request.Balance - total));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<AddPlotInstallmentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<AddPlotInstallmentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
