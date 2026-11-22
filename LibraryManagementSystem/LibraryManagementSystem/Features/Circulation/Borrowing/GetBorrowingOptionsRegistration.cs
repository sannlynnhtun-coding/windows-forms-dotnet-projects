using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Circulation.Borrowing;

#region Related declarations

public static class GetBorrowingOptionsRegistration
{
    public static IServiceCollection AddGetBorrowingOptionsFeature(this IServiceCollection services) => services.AddTransient<BorrowingGetBorrowingOptionsService>();
}

#endregion
