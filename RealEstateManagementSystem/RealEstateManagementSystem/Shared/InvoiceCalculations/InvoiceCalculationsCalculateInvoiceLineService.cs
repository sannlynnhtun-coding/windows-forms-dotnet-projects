using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Shared.InvoiceCalculations;

public sealed class InvoiceCalculationsCalculateInvoiceLineService()
{
    public Result<CalculateInvoiceLineResponse> CalculateInvoiceLine(CalculateInvoiceLineRequest request)
    {
        #region Calculate Invoice Line

        try
        {
            var result = InvoiceRules.Calculate(
                request.Quantity,
                request.Rate,
                request.TaxPercent,
                request.DiscountPercent);

            if (result.IsError)
                return Result<CalculateInvoiceLineResponse>.ValidationError(result.Message);

            var value = result.Data;

            return Result<CalculateInvoiceLineResponse>.Success(
                new(
                value.Quantity,
                value.Rate,
                value.Basic,
                value.Tax,
                value.Net,
                value.Discount,
                value.Amount));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CalculateInvoiceLineResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CalculateInvoiceLineResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
