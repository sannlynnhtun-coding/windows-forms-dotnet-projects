using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.DeactivateBorrower;

#region Related declarations

public static class DeactivateBorrowerRegistration
{
    public static IServiceCollection AddDeactivateBorrowerFeature(this IServiceCollection services) => services.AddTransient<DeactivateBorrowerService>();
}

#endregion
