using GymFitnessClub.Features.Hospitality.GymFitnessClub;
using GymFitnessClub.Shared.Database;

namespace GymFitnessClub;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<GymFitnessClubDatabase>();

        #endregion

        #region GymFitnessClub workflow

        services.AddTransient<GymFitnessClubForm>();
        services.AddTransient<GymFitnessClubShowGymFitnessClubService>();
        services.AddTransient<GymFitnessClubTask>();
        services.AddTransient<GymFitnessClubExecuteGymFitnessClubService>();

        #endregion

        return services;
    }
}
