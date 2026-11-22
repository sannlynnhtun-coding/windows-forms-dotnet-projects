using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.UpdateCustomerAccount;

#region Related declarations

public static class UpdateCustomerAccountRegistration
{
    public static IServiceCollection AddUpdateCustomerAccountFeature(this IServiceCollection services) => services.AddTransient<UpdateCustomerAccountService>();
}

#endregion
