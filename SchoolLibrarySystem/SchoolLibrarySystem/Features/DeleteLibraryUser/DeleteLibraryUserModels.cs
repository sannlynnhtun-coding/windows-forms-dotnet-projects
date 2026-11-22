using System;
using System.Data;
using System.Collections.Generic;


namespace SchoolLibrarySystem.Features.DeleteLibraryUser;

#region Data contracts

public sealed record DeleteLibraryUserRequest(string Id);

public sealed record DeleteLibraryUserResponse(int Id);

#endregion
