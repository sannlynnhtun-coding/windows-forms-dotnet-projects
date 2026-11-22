using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.Subjects;

#region Related declarations

public static class GetSubjectsRegistration
{
    public static IServiceCollection AddGetSubjectsFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmListofSubject>()
        .AddTransient<SubjectsGetSubjectsService>();
}

#endregion
