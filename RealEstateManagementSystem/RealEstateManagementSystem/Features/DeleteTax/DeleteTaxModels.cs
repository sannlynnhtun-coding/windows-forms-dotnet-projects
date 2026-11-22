using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.DeleteTax;

#region Data contracts

public sealed record DeleteTaxRequest(string ConnectionString, string TAXID);

public sealed record DeleteTaxResponse();

#endregion
