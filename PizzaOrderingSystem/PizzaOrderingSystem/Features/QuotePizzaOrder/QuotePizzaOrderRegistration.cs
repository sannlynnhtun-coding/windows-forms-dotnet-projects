using Microsoft.Extensions.DependencyInjection;


namespace PizzaOrderingSystem.Features.QuotePizzaOrder;

#region Related declarations

public static class QuotePizzaOrderRegistration
{
    public static IServiceCollection AddQuotePizzaOrderFeature(this IServiceCollection services) => services.AddTransient<QuotePizzaOrderService>();
}

#endregion
