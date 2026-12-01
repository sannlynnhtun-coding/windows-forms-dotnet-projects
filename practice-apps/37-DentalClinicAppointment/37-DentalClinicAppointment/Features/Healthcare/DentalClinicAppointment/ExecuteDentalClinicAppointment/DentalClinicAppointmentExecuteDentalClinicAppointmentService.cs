namespace DentalClinicAppointment.Features.Healthcare.DentalClinicAppointment;

public sealed class DentalClinicAppointmentExecuteDentalClinicAppointmentService
{
    private readonly DentalClinicAppointmentTask _task;

    public DentalClinicAppointmentExecuteDentalClinicAppointmentService(DentalClinicAppointmentTask task)
    {
        _task = task;
    }

    public Result<ExecuteDentalClinicAppointmentResponse> ExecuteDentalClinicAppointment(ExecuteDentalClinicAppointmentRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
