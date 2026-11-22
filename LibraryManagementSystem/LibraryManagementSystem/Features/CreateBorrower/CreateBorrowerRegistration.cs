using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.CreateBorrower;

#region Related declarations

public static class CreateBorrowerRegistration
{
    public static IServiceCollection AddCreateBorrowerFeature(this IServiceCollection services) => services.AddTransient<CreateBorrowerService>();
}

#endregion
