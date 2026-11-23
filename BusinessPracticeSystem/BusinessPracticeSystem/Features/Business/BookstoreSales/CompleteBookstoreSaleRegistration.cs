using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public static class CompleteBookstoreSaleRegistration
{
    public static IServiceCollection AddCompleteBookstoreSaleFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<BookstoreSalesCompleteBookstoreSaleService>();

        return services;

        #endregion
    }
}
