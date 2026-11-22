using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.DeleteCustomerAccount;

#region Data contracts

public sealed record DeleteCustomerAccountRequest(string ConnectionString, string ACCOUNTID);

public sealed record DeleteCustomerAccountResponse();

#endregion
