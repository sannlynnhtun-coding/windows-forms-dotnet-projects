using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.CreateAcademicYear;

#region Related declarations

public static class CreateAcademicYearRegistration
{
    public static IServiceCollection AddCreateAcademicYearFeature(this IServiceCollection services) => services.AddTransient<CreateAcademicYearService>();
}

#endregion
