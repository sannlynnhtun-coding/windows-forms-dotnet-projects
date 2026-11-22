using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetPayments;

#region Data contracts

public sealed record GetPaymentsRequest();

public sealed record GetPaymentsResponse(DataTable Table);

#endregion
