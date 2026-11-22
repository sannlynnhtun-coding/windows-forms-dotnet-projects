using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.Subjects;

#region Related declarations

public static class GetSubjectDetailsRegistration
{
    public static IServiceCollection AddGetSubjectDetailsFeature(this IServiceCollection services) => services.AddTransient<SubjectsGetSubjectDetailsService>();
}

#endregion
