using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CreateCompany;

#region Data contracts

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
