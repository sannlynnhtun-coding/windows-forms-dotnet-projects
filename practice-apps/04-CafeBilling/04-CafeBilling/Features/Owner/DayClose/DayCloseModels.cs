namespace CafeBilling.Features.Owner.DayClose;

#region Data contracts

public sealed record DrawerClose(
    string Day,
    long ExpectedMinor,
    long CountedMinor,
    long DifferenceMinor,
    string Operator,
    string ClosedUtc);

public sealed record DrawerPreview(string Day, long ExpectedMinor, DrawerClose? Existing);

public sealed record CloseDayRequest(string Day, long ExpectedMinor, long CountedMinor);

#endregion
