using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.UpdatePayment;

#region Data contracts

public sealed record UpdatePaymentRequest(
    string PAYID,
    string EMPID,
    DateTime SALDATE,
    string BASICSAL,
    string INCENTIVES,
    string APPRISAL);

public sealed record UpdatePaymentResponse(int AffectedRows);

#endregion
