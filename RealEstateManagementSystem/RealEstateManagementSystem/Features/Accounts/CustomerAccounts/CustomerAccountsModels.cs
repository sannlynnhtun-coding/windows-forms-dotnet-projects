using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Accounts.CustomerAccounts;

#region CreateCustomerAccount contracts

public sealed record CreateCustomerAccountRequest(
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

public sealed record CreateCustomerAccountResponse();

#endregion

#region DeleteCustomerAccount contracts

public sealed record DeleteCustomerAccountRequest(string ConnectionString, string ACCOUNTID);

public sealed record DeleteCustomerAccountResponse();

#endregion

#region GetCustomerAccountEditor contracts

public sealed record GetCustomerAccountEditorRequest(string ConnectionString);

public sealed record GetCustomerAccountEditorResponse(string NextId, DataTable Table);

#endregion

#region UpdateCustomerAccount contracts

public sealed record UpdateCustomerAccountRequest(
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

public sealed record UpdateCustomerAccountResponse();

#endregion
