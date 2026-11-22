using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetNextEstateItemNumber;

#region Data contracts

public sealed record GetNextEstateItemNumberRequest(string ConnectionString);

public sealed record GetNextEstateItemNumberResponse(int Id);

#endregion
