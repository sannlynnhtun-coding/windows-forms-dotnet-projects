using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.AcademicYears;

#region Related declarations

public static class UpdateAcademicYearRegistration
{
    public static IServiceCollection AddUpdateAcademicYearFeature(this IServiceCollection services) => services.AddTransient<AcademicYearsUpdateAcademicYearService>();
}

#endregion
