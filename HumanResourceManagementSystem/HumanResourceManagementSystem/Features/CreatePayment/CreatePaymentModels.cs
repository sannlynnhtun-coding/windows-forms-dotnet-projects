using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.CreatePayment;

#region Data contracts

public sealed record CreatePaymentRequest(
    string PAYID,
    string EMPID,
    DateTime SALDATE,
    string BASICSAL,
    string INCENTIVES,
    string APPRISAL);

public sealed record CreatePaymentResponse(int AffectedRows);

#endregion
