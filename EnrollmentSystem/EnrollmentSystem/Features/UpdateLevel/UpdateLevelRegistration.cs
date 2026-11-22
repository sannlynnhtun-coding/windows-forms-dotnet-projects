using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.UpdateLevel;

#region Related declarations

public static class UpdateLevelRegistration
{
    public static IServiceCollection AddUpdateLevelFeature(this IServiceCollection services) => services.AddTransient<UpdateLevelService>();
}

#endregion
