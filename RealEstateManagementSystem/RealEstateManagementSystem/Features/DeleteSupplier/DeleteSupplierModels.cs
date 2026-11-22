using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.DeleteSupplier;

#region Data contracts

public sealed record DeleteSupplierRequest(string ConnectionString, string ACCOUNTID);

public sealed record DeleteSupplierResponse();

#endregion
