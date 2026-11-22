using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Administration.Companies;

#region CreateCompany contracts

public sealed record CreateCompanyRequest(
    string Name,
    string Address,
    string Phone,
    string Email,
    string Web,
    DateTime YearFrom,
    DateTime YearTo,
    string Tin,
    string Cst,
    string Extra1,
    string Extra2);

public sealed record CreateCompanyResponse(int Id);

#endregion

#region GetCompanies contracts

public sealed record GetCompaniesRequest();

public sealed record GetCompaniesResponse(DataTable Table);

#endregion

#region UpdateCompany contracts

public sealed record UpdateCompanyRequest(
    int Id,
    string Name,
    string Address,
    string Phone,
    string Email,
    string Web,
    DateTime YearFrom,
    DateTime YearTo,
    string Tin,
    string Cst,
    string Extra1,
    string Extra2);

public sealed record UpdateCompanyResponse();

#endregion
