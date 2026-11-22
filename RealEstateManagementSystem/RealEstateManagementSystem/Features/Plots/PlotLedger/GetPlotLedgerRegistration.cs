using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotLedger;

#region Related declarations

public static class GetPlotLedgerRegistration
{
    public static IServiceCollection AddGetPlotLedgerFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.Ledger>()
        .AddTransient<PlotLedgerGetPlotLedgerService>();
}

#endregion
