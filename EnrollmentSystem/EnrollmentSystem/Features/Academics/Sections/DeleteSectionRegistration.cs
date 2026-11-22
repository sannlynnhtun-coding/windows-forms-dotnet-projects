using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.Sections;

#region Related declarations

public static class DeleteSectionRegistration
{
    public static IServiceCollection AddDeleteSectionFeature(this IServiceCollection services) => services.AddTransient<SectionsDeleteSectionService>();
}

#endregion
