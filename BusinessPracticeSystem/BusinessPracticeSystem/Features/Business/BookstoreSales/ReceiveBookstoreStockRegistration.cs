using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public static class ReceiveBookstoreStockRegistration
{
    public static IServiceCollection AddReceiveBookstoreStockFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<BookstoreSalesReceiveBookstoreStockService>();

        return services;

        #endregion
    }
}
