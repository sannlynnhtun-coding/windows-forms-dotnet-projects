using Shared;
using System;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Circulation.Borrowing;

#region Related declarations

internal static class BorrowingPolicy
{
    internal static Result<DateTime> DueDate(string purpose, DateTime now) => purpose switch
    {
        "Photocopy" => Result<DateTime>.Success(now.AddMinutes(30)),
        "Research" => Result<DateTime>.Success(now.Date.AddHours(now.Hour < 12 ? 11 : 17).AddMinutes(30)),
        "Overnight" => Result<DateTime>.Success(now.AddHours(24)),
        _ => Result<DateTime>.ValidationError("Please choose your purpose.")
    };
}

#endregion
