using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.UpdateAcademicYear;

#region Related declarations

public static class UpdateAcademicYearRegistration
{
    public static IServiceCollection AddUpdateAcademicYearFeature(this IServiceCollection services) => services.AddTransient<UpdateAcademicYearService>();
}

#endregion
