using DentalClinicAppointment.Features.Healthcare.DentalClinicAppointment;
using DentalClinicAppointment.Shared.Database;

namespace DentalClinicAppointment;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<DentalClinicAppointmentDatabase>();

        #endregion

        #region DentalClinicAppointment workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<DentalClinicAppointmentForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<DentalClinicAppointmentShowDentalClinicAppointmentService>();
        services.AddTransient<DentalClinicAppointmentTask>();
        services.AddTransient<DentalClinicAppointmentExecuteDentalClinicAppointmentService>();

        #endregion

        return services;
    }
}
