using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public static class SaveBookstoreBookRegistration
{
    public static IServiceCollection AddSaveBookstoreBookFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<BookstoreSalesSaveBookstoreBookService>();

        return services;

        #endregion
    }
}
