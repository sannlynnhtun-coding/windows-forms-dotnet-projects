using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Shared.InvoiceCalculations;

public sealed class InvoiceCalculationsCalculateInvoiceTotalsService()
{
    public Result<CalculateInvoiceTotalsResponse> CalculateInvoiceTotals(CalculateInvoiceTotalsRequest request)
    {
        #region Validate input

        if (request.Lines is null)
            return Result<CalculateInvoiceTotalsResponse>.ValidationError("Invoice lines are missing.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            int quantity = 0;
            decimal total = 0, tax = 0, discount = 0;

            if (!decimal.TryParse(request.Paid.IsNullOrEmpty() ? "0" : request.Paid, out decimal paid)
                || paid < 0)
                return Result<CalculateInvoiceTotalsResponse>.ValidationError("Enter a valid payment.");

            foreach (var line in request.Lines)
            {
                var result = InvoiceRules.Calculate(line.Quantity, line.Rate, line.TaxPercent, line.DiscountPercent);

                if (result.IsError)
                    return Result<CalculateInvoiceTotalsResponse>.ValidationError(result.Message);

                var value = result.Data;

                quantity = checked(quantity + value.Quantity);

                total = checked(total + value.Amount);

                tax = checked(tax + value.Tax);

                discount = checked(discount + value.Discount);
            }

            return Result<CalculateInvoiceTotalsResponse>.Success(new(quantity, total, tax, discount, total - paid));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CalculateInvoiceTotalsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CalculateInvoiceTotalsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
