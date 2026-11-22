using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CreatePurchaseInvoice;

#region Data contracts

public sealed record CreatePurchaseInvoiceLine(
    int ItemId,
    string Quantity,
    string Rate,
    string DiscountPercent,
    string SerialNumber,
    string ModelNumber);

public sealed record CreatePurchaseInvoiceRequest(
    string ConnectionString,
    string AccountName,
    DateTime Date,
    DateTime CreditDate,
    string LrNumber,
    string Transport,
    DateTime VendorDate,
    string VendorNumber,
    System.Collections.Generic.IReadOnlyList<CreatePurchaseInvoiceLine> Lines);

public sealed record CreatePurchaseInvoiceResponse(int Id, decimal Total);

#endregion
