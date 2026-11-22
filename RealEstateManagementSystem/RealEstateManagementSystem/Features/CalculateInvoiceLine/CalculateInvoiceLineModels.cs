using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CalculateInvoiceLine;

#region Data contracts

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
