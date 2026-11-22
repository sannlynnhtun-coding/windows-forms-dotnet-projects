using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.UpdateBorrower;

#region Related declarations

public static class UpdateBorrowerRegistration
{
    public static IServiceCollection AddUpdateBorrowerFeature(this IServiceCollection services) => services.AddTransient<UpdateBorrowerService>();
}

#endregion
