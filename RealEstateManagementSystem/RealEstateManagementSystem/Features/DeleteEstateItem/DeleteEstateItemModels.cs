using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.DeleteEstateItem;

#region Data contracts

public sealed record DeleteEstateItemRequest(string ConnectionString, int Id);

public sealed record DeleteEstateItemResponse();

#endregion
