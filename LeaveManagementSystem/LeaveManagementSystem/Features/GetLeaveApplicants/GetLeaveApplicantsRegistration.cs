using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetLeaveApplicants;

#region Related declarations

public static class GetLeaveApplicantsRegistration
{
    public static IServiceCollection AddGetLeaveApplicantsFeature(this IServiceCollection services) => services.AddTransient<GetLeaveApplicantsService>();
}

#endregion
