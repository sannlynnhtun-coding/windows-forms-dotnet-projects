using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetSubjectDetails;

#region Related declarations

public static class GetSubjectDetailsRegistration
{
    public static IServiceCollection AddGetSubjectDetailsFeature(this IServiceCollection services) => services.AddTransient<GetSubjectDetailsService>();
}

#endregion
