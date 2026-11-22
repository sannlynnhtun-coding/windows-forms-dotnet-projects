using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.DeletePayment;

#region Data contracts

public sealed record DeletePaymentRequest(string PAYID);

public sealed record DeletePaymentResponse(int AffectedRows);

#endregion
