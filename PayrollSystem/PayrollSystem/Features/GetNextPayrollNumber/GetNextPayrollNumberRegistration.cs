using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.GetNextPayrollNumber;

#region Related declarations

public static class GetNextPayrollNumberRegistration
{
    public static IServiceCollection AddGetNextPayrollNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextPayrollNumberService>();
}

#endregion
