using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public static class GetBookstoreSalesRegistration
{
    public static IServiceCollection AddGetBookstoreSalesFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<BookstoreSalesGetBookstoreSalesService>();

        return services;

        #endregion
    }
}
