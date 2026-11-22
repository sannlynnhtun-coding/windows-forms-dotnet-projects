using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.UpdateCompany;

#region Data contracts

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
