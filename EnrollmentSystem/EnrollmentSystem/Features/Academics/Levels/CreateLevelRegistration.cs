using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.Levels;

#region Related declarations

public static class CreateLevelRegistration
{
    public static IServiceCollection AddCreateLevelFeature(this IServiceCollection services) => services.AddTransient<LevelsCreateLevelService>();
}

#endregion
