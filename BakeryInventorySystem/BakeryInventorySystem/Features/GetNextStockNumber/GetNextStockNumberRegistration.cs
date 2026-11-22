using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.GetNextStockNumber;

#region Related declarations

public static class GetNextStockNumberRegistration
{
    public static IServiceCollection AddGetNextStockNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextStockNumberService>();
}

#endregion
