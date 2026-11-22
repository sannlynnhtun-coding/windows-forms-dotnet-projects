using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CheckApplicationLicense;

#region Data contracts

public sealed record CheckApplicationLicenseRequest(string ConnectionString);

public sealed record CheckApplicationLicenseResponse(DateTime Expiration, int RemainingDays);

#endregion
