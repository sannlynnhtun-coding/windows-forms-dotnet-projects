using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetNextEmployeeNumber;

#region Related declarations

public static class GetNextEmployeeNumberRegistration
{
    public static IServiceCollection AddGetNextEmployeeNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextEmployeeNumberService>();
}

#endregion
