using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.Levels;

#region Related declarations

public static class DeleteLevelRegistration
{
    public static IServiceCollection AddDeleteLevelFeature(this IServiceCollection services) => services.AddTransient<LevelsDeleteLevelService>();
}

#endregion
