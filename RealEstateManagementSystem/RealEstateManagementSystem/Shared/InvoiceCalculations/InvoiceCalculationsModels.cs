using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Shared.InvoiceCalculations;

#region CalculateInvoiceLine contracts

public sealed record CalculateInvoiceLineRequest(
    string Quantity,
    string Rate,
    string TaxPercent,
    string DiscountPercent);

public sealed record CalculateInvoiceLineResponse(
    int Quantity,
    decimal Rate,
    decimal Basic,
    decimal Tax,
    decimal Net,
    decimal Discount,
    decimal Amount);

#endregion

#region CalculateInvoiceTotals contracts

public sealed record CalculateInvoiceTotalsLine(string Quantity, string Rate, string TaxPercent, string DiscountPercent);

public sealed record CalculateInvoiceTotalsRequest(
    System.Collections.Generic.IReadOnlyList<CalculateInvoiceTotalsLine> Lines,
    string Paid);

public sealed record CalculateInvoiceTotalsResponse(
    int Quantity,
    decimal Total,
    decimal Tax,
    decimal Discount,
    decimal Due);

#endregion
