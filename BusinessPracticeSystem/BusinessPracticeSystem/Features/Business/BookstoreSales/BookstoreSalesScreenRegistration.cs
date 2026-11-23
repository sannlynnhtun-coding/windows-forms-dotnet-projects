using BusinessPracticeSystem.Shared.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public static class BookstoreSalesScreenRegistration
{
    public static IServiceCollection AddBookstoreSalesScreen(this IServiceCollection services)
    {
        #region Register this workflow starting screen

        services.AddTransient<BookstoreSalesForm>();

        services.AddSingleton(
            new TitleScreenRoute(
            12,
            provider => provider.GetRequiredService<BookstoreSalesForm>()));

        return services;

        #endregion
    }
}
