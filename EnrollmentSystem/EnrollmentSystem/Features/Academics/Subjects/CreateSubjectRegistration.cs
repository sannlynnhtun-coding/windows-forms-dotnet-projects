using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.Subjects;

#region Related declarations

public static class CreateSubjectRegistration
{
    public static IServiceCollection AddCreateSubjectFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmSubjects>()
        .AddTransient<SubjectsCreateSubjectService>();
}

#endregion
