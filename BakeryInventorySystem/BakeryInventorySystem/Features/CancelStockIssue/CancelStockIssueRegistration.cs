using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.CancelStockIssue;

#region Related declarations

public static class CancelStockIssueRegistration
{
    public static IServiceCollection AddCancelStockIssueFeature(this IServiceCollection services) => services.AddTransient<CancelStockIssueService>();
}

#endregion
