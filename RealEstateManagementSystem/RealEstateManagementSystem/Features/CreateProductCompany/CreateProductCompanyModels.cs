using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CreateProductCompany;

#region Data contracts

public sealed record CreateProductCompanyRequest(
    string ConnectionString,
    string PRODUCTCOMPANYID,
    string PRODUCTCOMPANYNAME);

public sealed record CreateProductCompanyResponse();

#endregion
