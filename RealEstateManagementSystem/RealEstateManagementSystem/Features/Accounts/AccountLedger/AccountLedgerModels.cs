using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Accounts.AccountLedger;

#region GetAccountLedger contracts

public sealed record GetAccountLedgerRequest(string ConnectionString, int Id);

public sealed record GetAccountLedgerResponse(DataTable Table);

#endregion
