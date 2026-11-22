using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CalculateInvoiceTotals;

#region Data contracts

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
