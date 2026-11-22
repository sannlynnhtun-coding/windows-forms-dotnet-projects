using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.Levels;

#region Related declarations

public static class UpdateLevelRegistration
{
    public static IServiceCollection AddUpdateLevelFeature(this IServiceCollection services) => services.AddTransient<LevelsUpdateLevelService>();
}

#endregion
