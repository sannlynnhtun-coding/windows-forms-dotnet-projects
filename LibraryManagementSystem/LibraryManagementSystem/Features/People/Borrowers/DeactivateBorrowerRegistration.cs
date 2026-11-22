using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.People.Borrowers;

#region Related declarations

public static class DeactivateBorrowerRegistration
{
    public static IServiceCollection AddDeactivateBorrowerFeature(this IServiceCollection services) => services.AddTransient<BorrowersDeactivateBorrowerService>();
}

#endregion
