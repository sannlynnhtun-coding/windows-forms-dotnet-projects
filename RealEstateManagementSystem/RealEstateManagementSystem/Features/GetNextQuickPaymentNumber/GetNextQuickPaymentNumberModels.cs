using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetNextQuickPaymentNumber;

#region Data contracts

public sealed record GetNextQuickPaymentNumberRequest(string ConnectionString);

public sealed record GetNextQuickPaymentNumberResponse(int Id);

#endregion
