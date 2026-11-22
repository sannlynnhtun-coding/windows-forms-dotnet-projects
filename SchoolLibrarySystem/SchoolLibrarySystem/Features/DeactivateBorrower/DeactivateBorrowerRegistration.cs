using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.DeactivateBorrower;

#region Related declarations

public static class DeactivateBorrowerRegistration
{
    public static IServiceCollection AddDeactivateBorrowerFeature(this IServiceCollection services) => services.AddTransient<DeactivateBorrowerService>();
}

#endregion
