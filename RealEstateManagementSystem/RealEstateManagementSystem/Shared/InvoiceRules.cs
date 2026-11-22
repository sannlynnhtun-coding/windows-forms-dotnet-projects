using System;

namespace RealEstateManagementSystem.Shared;

internal sealed record InvoiceAmounts(
    int Quantity,
    decimal Rate,
    decimal TaxPercent,
    decimal DiscountPercent,
    decimal Basic,
    decimal Tax,
    decimal Net,
    decimal Discount,
    decimal Amount);

internal static class InvoiceRules
{
    internal static Result<InvoiceAmounts> Calculate(
        string quantity,
        string rate,
        string taxPercent,
        string discountPercent)
    {
        #region Validate input

        if (!int.TryParse(quantity, out int qty) || qty <= 0 || !decimal.TryParse(rate, out decimal price) || price < 0
            || !decimal.TryParse(taxPercent, out decimal tax)
            || tax < 0
            || tax > 100
            || !decimal.TryParse(discountPercent, out decimal discount)
            || discount < 0
            || discount > 100)
            return Result<InvoiceAmounts>.ValidationError(
                "Enter a positive whole quantity, valid price and percentages from 0 to 100.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            decimal basic = checked(qty * price), vat = checked(basic * tax / 100), net = checked(basic + vat), reduction = checked(net * discount / 100);

            return Result<InvoiceAmounts>.Success(
                new(
                qty,
                price,
                tax,
                discount,
                basic,
                vat,
                net,
                reduction,
                checked(net - reduction)));
        }
        catch (OverflowException)
        {
            return Result<InvoiceAmounts>.ValidationError("Invoice amount exceeds the supported range.");
        }

        #endregion
    }
}
