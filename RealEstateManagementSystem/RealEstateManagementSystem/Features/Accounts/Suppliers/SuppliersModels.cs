using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Accounts.Suppliers;

#region CreateSupplier contracts

public sealed record CreateSupplierRequest(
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

public sealed record CreateSupplierResponse();

#endregion

#region DeleteSupplier contracts

public sealed record DeleteSupplierRequest(string ConnectionString, string ACCOUNTID);

public sealed record DeleteSupplierResponse();

#endregion

#region GetSupplierEditor contracts

public sealed record GetSupplierEditorRequest(string ConnectionString);

public sealed record GetSupplierEditorResponse(string NextId, DataTable Table);

#endregion

#region UpdateSupplier contracts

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
