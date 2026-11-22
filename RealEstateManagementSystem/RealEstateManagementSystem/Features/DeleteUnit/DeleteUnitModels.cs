using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.DeleteUnit;

#region Data contracts

public sealed record DeleteUnitRequest(string ConnectionString, string UNITID);

public sealed record DeleteUnitResponse();

#endregion
