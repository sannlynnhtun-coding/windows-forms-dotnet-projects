using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.GetStockIssues;

#region Related declarations

public static class GetStockIssuesRegistration
{
    public static IServiceCollection AddGetStockIssuesFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmListStockout>()
        .AddTransient<GetStockIssuesService>();
}

#endregion
