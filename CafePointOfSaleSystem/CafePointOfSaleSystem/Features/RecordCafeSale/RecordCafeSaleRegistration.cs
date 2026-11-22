using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.RecordCafeSale;

#region Related declarations

public static class RecordCafeSaleRegistration
{
    public static IServiceCollection AddRecordCafeSaleFeature(this IServiceCollection services) => services.AddTransient<RecordCafeSaleService>();
}

#endregion
