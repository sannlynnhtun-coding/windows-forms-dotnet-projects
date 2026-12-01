namespace ApartmentTenantRent.Features.Hospitality.ApartmentTenantRent;

public sealed class ApartmentTenantRentExecuteApartmentTenantRentService
{
    private readonly ApartmentTenantRentTask _task;

    public ApartmentTenantRentExecuteApartmentTenantRentService(ApartmentTenantRentTask task)
    {
        _task = task;
    }

    public Result<ExecuteApartmentTenantRentResponse> ExecuteApartmentTenantRent(ExecuteApartmentTenantRentRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
