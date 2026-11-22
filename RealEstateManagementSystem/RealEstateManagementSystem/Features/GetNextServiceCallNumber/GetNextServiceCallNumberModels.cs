using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetNextServiceCallNumber;

#region Data contracts

public sealed record GetNextServiceCallNumberRequest(string ConnectionString);

public sealed record GetNextServiceCallNumberResponse(int Id);

#endregion
