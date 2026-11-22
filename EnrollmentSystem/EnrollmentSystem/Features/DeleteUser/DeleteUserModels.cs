using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.DeleteUser;

#region Data contracts

public sealed record DeleteUserRequest(string Id);

public sealed record DeleteUserResponse();

#endregion
