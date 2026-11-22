using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.UpdateSupplier;

#region Data contracts

public sealed record UpdateSupplierRequest(
    string ConnectionString,
    string ACCOUNTID,
    string ACCOUNTNAME,
    string ADDRESS,
    string PHONE,
    string EMAIL,
    string EXTRA,
    string EXTRA1,
    string OPBAL,
    string DC);

public sealed record UpdateSupplierResponse();

#endregion
