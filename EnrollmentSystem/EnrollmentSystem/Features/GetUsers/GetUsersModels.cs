using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetUsers;

#region Data contracts

public sealed record GetUsersRequest();

public sealed record GetUsersResponse(DataTable Table);

#endregion
