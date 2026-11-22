using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Sales.SaleInvoices;

#region CreateSaleInvoice contracts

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

#region GetNextSaleInvoiceNumber contracts

public sealed record GetNextSaleInvoiceNumberRequest(string ConnectionString);

public sealed record GetNextSaleInvoiceNumberResponse(int Id);

#endregion

#region GetSaleInvoiceReport contracts

public sealed record GetSaleInvoiceReportRequest(string ConnectionString, int Id);

public sealed record GetSaleInvoiceReportResponse(DataSet Data);

#endregion
