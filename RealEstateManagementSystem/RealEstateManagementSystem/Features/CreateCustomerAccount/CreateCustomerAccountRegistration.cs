using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreateCustomerAccount;

#region Related declarations

public static class CreateCustomerAccountRegistration
{
    public static IServiceCollection AddCreateCustomerAccountFeature(this IServiceCollection services) => services.AddTransient<CreateCustomerAccountService>();
}

#endregion
