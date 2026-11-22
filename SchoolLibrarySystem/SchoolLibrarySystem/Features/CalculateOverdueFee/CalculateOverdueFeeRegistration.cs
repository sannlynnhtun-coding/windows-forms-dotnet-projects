using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.CalculateOverdueFee;

#region Related declarations

public static class CalculateOverdueFeeRegistration
{
    public static IServiceCollection AddCalculateOverdueFeeFeature(this IServiceCollection services) => services.AddTransient<CalculateOverdueFeeService>();
}

#endregion
