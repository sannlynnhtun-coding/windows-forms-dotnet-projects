using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.IssueStock;

#region Related declarations

public static class IssueStockRegistration
{
    public static IServiceCollection AddIssueStockFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmStockout>()
        .AddTransient<IssueStockService>();
}

#endregion
