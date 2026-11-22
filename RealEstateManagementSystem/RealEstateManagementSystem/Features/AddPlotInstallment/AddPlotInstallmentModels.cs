using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.AddPlotInstallment;

#region Data contracts

public sealed record AddPlotInstallmentExisting(int Number, int Amount);

public sealed record AddPlotInstallmentRequest(
    int Balance,
    System.Collections.Generic.IReadOnlyList<AddPlotInstallmentExisting> Existing,
    string Amount,
    DateTime Date);

public sealed record AddPlotInstallmentResponse(int Number, int Amount, DateTime Date, int Total, int Remaining);

#endregion
