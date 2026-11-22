using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetUsers;

#region Data contracts

public sealed record GetUsersRequest();

public sealed record GetUsersResponse(DataTable Table);

#endregion
