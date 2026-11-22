using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.Subjects;

#region Related declarations

public static class DeleteSubjectRegistration
{
    public static IServiceCollection AddDeleteSubjectFeature(this IServiceCollection services) => services.AddTransient<SubjectsDeleteSubjectService>();
}

#endregion
