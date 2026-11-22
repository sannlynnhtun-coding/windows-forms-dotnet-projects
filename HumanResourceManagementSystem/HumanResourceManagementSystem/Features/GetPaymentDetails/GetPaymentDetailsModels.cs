using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetPaymentDetails;

#region Data contracts

public sealed record GetPaymentDetailsRequest(string Search);

public sealed record GetPaymentDetailsResponse(DataTable Table);

#endregion
