using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetNextPurchaseInvoiceNumber;

#region Data contracts

public sealed record GetNextPurchaseInvoiceNumberRequest(string ConnectionString);

public sealed record GetNextPurchaseInvoiceNumberResponse(int Id);

#endregion
