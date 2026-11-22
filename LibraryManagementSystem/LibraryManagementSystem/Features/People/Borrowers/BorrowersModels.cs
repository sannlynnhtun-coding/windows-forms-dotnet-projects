using System.Collections.Generic;
using System.Data;
using System;

namespace LibraryManagementSystem.Features.People.Borrowers;

#region CreateBorrower contracts

public sealed record CreateBorrowerRequest(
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

public sealed record CreateBorrowerResponse(string BorrowerId);

#endregion

#region DeactivateBorrower contracts

public sealed record DeactivateBorrowerRequest(string BorrowerId);

public sealed record DeactivateBorrowerResponse(string BorrowerId);

#endregion

#region GetBorrowers contracts

public sealed record GetBorrowersRequest();

public sealed record GetBorrowersResponse(DataTable Table);

#endregion

#region UpdateBorrower contracts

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
