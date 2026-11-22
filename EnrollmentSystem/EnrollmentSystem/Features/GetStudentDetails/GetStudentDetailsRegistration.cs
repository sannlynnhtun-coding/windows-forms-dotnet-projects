using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetStudentDetails;

#region Related declarations

public static class GetStudentDetailsRegistration
{
    public static IServiceCollection AddGetStudentDetailsFeature(this IServiceCollection services) => services.AddTransient<GetStudentDetailsService>();
}

#endregion
