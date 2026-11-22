namespace LibraryManagementSystem.Features.CalculateOverdueFee;

#region Data contracts

public sealed record CalculateOverdueFeeRequest(string Hours, string Interval, string Rate, string Tendered);

public sealed record CalculateOverdueFeeResponse(decimal Total, decimal Change);

#endregion
