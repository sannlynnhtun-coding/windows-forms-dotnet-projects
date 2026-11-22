using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CreateUnit;

#region Data contracts

public sealed record CreateUnitRequest(string ConnectionString, string UNITID, string UNITNAME);

public sealed record CreateUnitResponse();

#endregion
