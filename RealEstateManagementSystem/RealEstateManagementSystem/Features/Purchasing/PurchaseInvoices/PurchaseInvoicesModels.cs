using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Purchasing.PurchaseInvoices;

#region CreatePurchaseInvoice contracts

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

#region GetNextPurchaseInvoiceNumber contracts

public sealed record GetNextPurchaseInvoiceNumberRequest(string ConnectionString);

public sealed record GetNextPurchaseInvoiceNumberResponse(int Id);

#endregion
