using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.SavePayroll;

#region Related declarations

public static class SavePayrollRegistration
{
    public static IServiceCollection AddSavePayrollFeature(this IServiceCollection services) => services.AddTransient<SavePayrollService>();
}

#endregion
