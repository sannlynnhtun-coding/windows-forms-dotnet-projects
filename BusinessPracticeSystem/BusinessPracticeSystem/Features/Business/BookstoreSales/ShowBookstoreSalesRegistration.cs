using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public static class ShowBookstoreSalesRegistration
{
    public static IServiceCollection AddShowBookstoreSalesFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<BookstoreSalesShowBookstoreSalesService>();

        return services;

        #endregion
    }
}
