using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.People.Borrowers;

#region Related declarations

public static class CreateBorrowerRegistration
{
    public static IServiceCollection AddCreateBorrowerFeature(this IServiceCollection services) => services.AddTransient<BorrowersCreateBorrowerService>();
}

#endregion
