using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CreateTax;

#region Data contracts

public sealed record CreateTaxRequest(
    string ConnectionString,
    string TAXID,
    string TAXNAME,
    string TAXATIONTYPE,
    string TAXPER);

public sealed record CreateTaxResponse();

#endregion
