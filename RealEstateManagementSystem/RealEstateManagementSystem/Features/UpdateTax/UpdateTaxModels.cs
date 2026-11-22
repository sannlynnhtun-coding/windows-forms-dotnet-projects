using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.UpdateTax;

#region Data contracts

public sealed record UpdateTaxRequest(
    string ConnectionString,
    string TAXID,
    string TAXNAME,
    string TAXATIONTYPE,
    string TAXPER);

public sealed record UpdateTaxResponse();

#endregion
