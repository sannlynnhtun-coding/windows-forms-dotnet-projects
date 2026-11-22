using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Catalog.ProductCompanies;

#region CreateProductCompany contracts

public sealed record CreateProductCompanyRequest(
    string ConnectionString,
    string PRODUCTCOMPANYID,
    string PRODUCTCOMPANYNAME);

public sealed record CreateProductCompanyResponse();

#endregion

#region DeleteProductCompany contracts

public sealed record DeleteProductCompanyRequest(string ConnectionString, string PRODUCTCOMPANYID);

public sealed record DeleteProductCompanyResponse();

#endregion

#region GetProductCompanyEditor contracts

public sealed record GetProductCompanyEditorRequest(string ConnectionString);

public sealed record GetProductCompanyEditorResponse(string NextId, DataTable Table);

#endregion

#region UpdateProductCompany contracts

public sealed record UpdateProductCompanyRequest(
    string ConnectionString,
    string PRODUCTCOMPANYID,
    string PRODUCTCOMPANYNAME);

public sealed record UpdateProductCompanyResponse();

#endregion
