using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CreateSaleInvoice;

#region Data contracts

public sealed record CreateSaleInvoiceLine(
    int ItemId,
    string Quantity,
    string Rate,
    string DiscountPercent,
    string SerialNumber,
    string ModelNumber);

public sealed record CreateSaleInvoiceRequest(
    string ConnectionString,
    string AccountName,
    DateTime Date,
    DateTime CreditDate,
    string LrNumber,
    string Transport,
    string Paid,
    System.Collections.Generic.IReadOnlyList<CreateSaleInvoiceLine> Lines);

public sealed record CreateSaleInvoiceResponse(int Id, decimal Total);

#endregion
