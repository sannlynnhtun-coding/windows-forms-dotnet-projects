using System;


namespace LeaveManagementSystem.Shared;

#region Related declarations

internal static class LeaveRules
{
    // Preserve the ordinary-request half-day policy encoded by the original form.
    // Invalid reverse dates must never credit a negative leave deduction.
    internal static Result<decimal> Duration(DateTime start, DateTime end) => end.Date < start.Date ? Result<decimal>.ValidationError(
        "Leave end date must not be before start date.") : Result<decimal>.Success(
        0.5m);

    internal static bool Adult(DateTime birth, DateTime today) => birth.Date <= today.Date.AddYears(-18);
}

#endregion
