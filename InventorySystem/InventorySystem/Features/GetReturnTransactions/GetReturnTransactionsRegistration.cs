using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetReturnTransactions;

#region Related declarations

public static class GetReturnTransactionsRegistration
{
    public static IServiceCollection AddGetReturnTransactionsFeature(this IServiceCollection services) => services.AddTransient<GetReturnTransactionsService>();
}

#endregion
