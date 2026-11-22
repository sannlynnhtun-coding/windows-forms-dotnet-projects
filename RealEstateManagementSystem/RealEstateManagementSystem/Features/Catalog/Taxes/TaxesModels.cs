using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Catalog.Taxes;

#region CreateTax contracts

public sealed record CreateTaxRequest(
    string ConnectionString,
    string TAXID,
    string TAXNAME,
    string TAXATIONTYPE,
    string TAXPER);

public sealed record CreateTaxResponse();

#endregion

#region DeleteTax contracts

public sealed record DeleteTaxRequest(string ConnectionString, string TAXID);

public sealed record DeleteTaxResponse();

#endregion

#region GetTaxEditor contracts

public sealed record GetTaxEditorRequest(string ConnectionString);

public sealed record GetTaxEditorResponse(string NextId, DataTable Table);

#endregion

#region UpdateTax contracts

public sealed record UpdateTaxRequest(
    string ConnectionString,
    string TAXID,
    string TAXNAME,
    string TAXATIONTYPE,
    string TAXPER);

public sealed record UpdateTaxResponse();

#endregion
