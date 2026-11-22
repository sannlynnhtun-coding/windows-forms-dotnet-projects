using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.UpdateProductCompany;

#region Data contracts

public sealed record UpdateProductCompanyRequest(
    string ConnectionString,
    string PRODUCTCOMPANYID,
    string PRODUCTCOMPANYNAME);

public sealed record UpdateProductCompanyResponse();

#endregion
