using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.CalculatePayment;

#region Data contracts

public sealed record CalculatePaymentRequest(string Basic, string Incentive, string Appraisal);

public sealed record CalculatePaymentResponse(decimal Total);

#endregion
