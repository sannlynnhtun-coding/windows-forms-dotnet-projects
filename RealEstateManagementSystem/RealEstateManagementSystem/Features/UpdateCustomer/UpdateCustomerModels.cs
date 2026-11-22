using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.UpdateCustomer;

#region Data contracts

public sealed record UpdateCustomerRequest(
    string ConnectionString,
    string CUSTOMERNAME,
    string ADDRESS,
    string PHONENO,
    string MOBILENO,
    string EMAIL,
    string EXTRADETAIL,
    string EXTRADETAIL1,
    string CUSTOMERID);

public sealed record UpdateCustomerResponse();

#endregion
