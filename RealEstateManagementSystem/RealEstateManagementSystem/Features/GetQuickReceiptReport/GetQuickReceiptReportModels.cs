using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetQuickReceiptReport;

#region Data contracts

public sealed record GetQuickReceiptReportRequest(string ConnectionString, int PostingId);

public sealed record GetQuickReceiptReportResponse(DataSet Data);

#endregion
