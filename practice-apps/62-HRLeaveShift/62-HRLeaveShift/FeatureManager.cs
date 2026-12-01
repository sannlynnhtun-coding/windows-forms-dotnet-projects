using HRLeaveShift.Features.Enterprise.HRLeaveShift;
using HRLeaveShift.Shared.Database;

namespace HRLeaveShift;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<HRLeaveShiftDatabase>();

        #endregion

        #region HRLeaveShift workflow

        services.AddTransient<HRLeaveShiftForm>();
        services.AddTransient<HRLeaveShiftShowHRLeaveShiftService>();
        services.AddTransient<HRLeaveShiftTask>();
        services.AddTransient<HRLeaveShiftExecuteHRLeaveShiftService>();

        #endregion

        return services;
    }
}
