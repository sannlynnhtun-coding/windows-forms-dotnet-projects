using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.FindPayments;

#region Data contracts

public sealed record FindPaymentsRequest(string PAYID);

public sealed record FindPaymentsResponse(DataTable Table);

#endregion
