using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Shared.CatalogLookups;

#region GetEstateLookups contracts

public sealed record GetEstateLookupsRequest(string ConnectionString);

public sealed record GetEstateLookupsResponse(
    DataTable Groups,
    DataTable Companies,
    DataTable Units,
    DataTable Taxes,
    DataTable Items,
    DataTable Accounts);

#endregion

#region GetInvoiceItem contracts

public sealed record GetInvoiceItemRequest(string ConnectionString, string Name);

public sealed record GetInvoiceItemResponse(DataTable Table);

#endregion
