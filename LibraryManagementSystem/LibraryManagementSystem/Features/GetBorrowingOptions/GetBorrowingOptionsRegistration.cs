using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetBorrowingOptions;

#region Related declarations

public static class GetBorrowingOptionsRegistration
{
    public static IServiceCollection AddGetBorrowingOptionsFeature(this IServiceCollection services) => services.AddTransient<GetBorrowingOptionsService>();
}

#endregion
