using UniversityDormitoryHostel.Features.Education.UniversityDormitoryHostel;
using UniversityDormitoryHostel.Shared.Database;

namespace UniversityDormitoryHostel;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<UniversityDormitoryHostelDatabase>();

        #endregion

        #region UniversityDormitoryHostel workflow

        services.AddTransient<UniversityDormitoryHostelForm>();
        services.AddTransient<UniversityDormitoryHostelShowUniversityDormitoryHostelService>();
        services.AddTransient<UniversityDormitoryHostelTask>();
        services.AddTransient<UniversityDormitoryHostelExecuteUniversityDormitoryHostelService>();

        #endregion

        return services;
    }
}
