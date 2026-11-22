using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetSaleInvoiceReport;

#region Data contracts

public sealed record GetSaleInvoiceReportRequest(string ConnectionString, int Id);

public sealed record GetSaleInvoiceReportResponse(DataSet Data);

#endregion
