using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.People.Borrowers;

#region Related declarations

public static class UpdateBorrowerRegistration
{
    public static IServiceCollection AddUpdateBorrowerFeature(this IServiceCollection services) => services.AddTransient<BorrowersUpdateBorrowerService>();
}

#endregion
