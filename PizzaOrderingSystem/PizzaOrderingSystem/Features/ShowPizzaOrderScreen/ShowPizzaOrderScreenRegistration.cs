using Microsoft.Extensions.DependencyInjection;


namespace PizzaOrderingSystem.Features.ShowPizzaOrderScreen;

#region Related declarations

public static class ShowPizzaOrderScreenRegistration
{
    public static IServiceCollection AddShowPizzaOrderScreenFeature(this IServiceCollection services) => services.AddTransient<PizzaOrderingSystem.Form1>();
}

#endregion
