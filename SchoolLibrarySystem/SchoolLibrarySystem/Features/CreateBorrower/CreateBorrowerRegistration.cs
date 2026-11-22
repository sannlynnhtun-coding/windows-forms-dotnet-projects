using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.CreateBorrower;

#region Related declarations

public static class CreateBorrowerRegistration
{
    public static IServiceCollection AddCreateBorrowerFeature(this IServiceCollection services) => services.AddTransient<CreateBorrowerService>();
}

#endregion
