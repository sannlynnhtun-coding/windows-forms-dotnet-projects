using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CreateCustomer;

#region Data contracts

public sealed record CreateCustomerRequest(
    string ConnectionString,
    string CUSTOMERNAME,
    string ADDRESS,
    string PHONENO,
    string MOBILENO,
    string EMAIL,
    string EXTRADETAIL,
    string EXTRADETAIL1);

public sealed record CreateCustomerResponse();

#endregion
