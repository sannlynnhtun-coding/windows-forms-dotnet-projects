using DentalClinicAppointment.Shared.Database;

namespace DentalClinicAppointment.Features.Home.Overview;

public sealed class HomeShowOverviewService(DentalClinicAppointmentDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.RecordsCount));

        #endregion
    }
}
