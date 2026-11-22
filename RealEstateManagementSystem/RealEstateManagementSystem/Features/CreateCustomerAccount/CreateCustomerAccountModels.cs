using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CreateCustomerAccount;

#region Data contracts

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
