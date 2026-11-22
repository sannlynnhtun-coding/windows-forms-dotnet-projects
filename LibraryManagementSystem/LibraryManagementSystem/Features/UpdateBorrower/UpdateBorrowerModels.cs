using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.UpdateBorrower;

#region Data contracts

public sealed record UpdateBorrowerRequest(
    string BorrowerId,
    string Firstname,
    string Lastname,
    string MiddleName,
    string Address,
    string Sex,
    string Contact,
    string CourseYear,
    string SourcePhoto,
    string ExistingPhoto);

public sealed record UpdateBorrowerResponse(string BorrowerId);

#endregion
