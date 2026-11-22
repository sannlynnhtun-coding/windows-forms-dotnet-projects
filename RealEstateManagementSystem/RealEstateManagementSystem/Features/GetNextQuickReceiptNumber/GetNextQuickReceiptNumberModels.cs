using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetNextQuickReceiptNumber;

#region Data contracts

public sealed record GetNextQuickReceiptNumberRequest(string ConnectionString);

public sealed record GetNextQuickReceiptNumberResponse(int Id);

#endregion
