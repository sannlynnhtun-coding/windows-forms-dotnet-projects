using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetAccountLedger;

#region Data contracts

public sealed record GetAccountLedgerRequest(string ConnectionString, int Id);

public sealed record GetAccountLedgerResponse(DataTable Table);

#endregion
