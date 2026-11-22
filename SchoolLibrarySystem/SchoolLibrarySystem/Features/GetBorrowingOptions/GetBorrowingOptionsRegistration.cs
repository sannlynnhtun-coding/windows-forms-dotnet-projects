using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetBorrowingOptions;

#region Related declarations

public static class GetBorrowingOptionsRegistration
{
    public static IServiceCollection AddGetBorrowingOptionsFeature(this IServiceCollection services) => services.AddTransient<GetBorrowingOptionsService>();
}

#endregion
