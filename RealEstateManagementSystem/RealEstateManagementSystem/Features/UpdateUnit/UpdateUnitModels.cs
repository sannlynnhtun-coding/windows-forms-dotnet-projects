using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.UpdateUnit;

#region Data contracts

public sealed record UpdateUnitRequest(string ConnectionString, string UNITID, string UNITNAME);

public sealed record UpdateUnitResponse();

#endregion
