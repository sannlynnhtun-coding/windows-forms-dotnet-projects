using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.ShowCafeSaleScreen;

#region Related declarations

public static class ShowCafeSaleScreenRegistration
{
    public static IServiceCollection AddShowCafeSaleScreenFeature(this IServiceCollection services) => services.AddTransient<CafePointOfSaleSystem.Form1>();
}

#endregion
