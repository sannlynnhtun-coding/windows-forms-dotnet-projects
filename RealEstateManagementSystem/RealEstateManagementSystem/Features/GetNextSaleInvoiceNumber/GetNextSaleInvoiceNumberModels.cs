using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetNextSaleInvoiceNumber;

#region Data contracts

public sealed record GetNextSaleInvoiceNumberRequest(string ConnectionString);

public sealed record GetNextSaleInvoiceNumberResponse(int Id);

#endregion
