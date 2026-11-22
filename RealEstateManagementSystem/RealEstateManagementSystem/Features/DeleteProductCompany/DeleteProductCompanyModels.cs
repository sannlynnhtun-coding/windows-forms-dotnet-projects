using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.DeleteProductCompany;

#region Data contracts

public sealed record DeleteProductCompanyRequest(string ConnectionString, string PRODUCTCOMPANYID);

public sealed record DeleteProductCompanyResponse();

#endregion
