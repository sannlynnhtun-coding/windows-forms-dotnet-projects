using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.People.Customers;

#region CreateCustomer contracts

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

#region GetCustomerEditor contracts

public sealed record GetCustomerEditorRequest(string ConnectionString);

public sealed record GetCustomerEditorResponse(string NextId, DataTable Table);

#endregion

#region UpdateCustomer contracts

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
