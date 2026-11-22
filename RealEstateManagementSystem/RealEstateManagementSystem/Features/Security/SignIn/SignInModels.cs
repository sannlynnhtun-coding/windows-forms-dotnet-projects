using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Security.SignIn;

#region AuthenticateUser contracts

public sealed record AuthenticateUserRequest(string Username, string Password, string CompanyConnectionString = null);

public sealed record AuthenticateUserResponse(string Username, string AccountType);

#endregion

#region CheckApplicationLicense contracts

public sealed record CheckApplicationLicenseRequest(string ConnectionString);

public sealed record CheckApplicationLicenseResponse(DateTime Expiration, int RemainingDays);

#endregion
