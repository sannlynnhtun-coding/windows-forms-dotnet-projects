using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetInvoiceItem;

#region Data contracts

public sealed record GetInvoiceItemRequest(string ConnectionString, string Name);

public sealed record GetInvoiceItemResponse(DataTable Table);

#endregion
