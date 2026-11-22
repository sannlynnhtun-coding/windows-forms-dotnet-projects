using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.DeactivateBorrower;

#region Data contracts

public sealed record DeactivateBorrowerRequest(string BorrowerId);

public sealed record DeactivateBorrowerResponse(string BorrowerId);

#endregion
