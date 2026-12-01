namespace CustomerRelationshipManagement.Features.Enterprise.CustomerRelationshipManagement;

public sealed class CustomerRelationshipManagementExecuteCustomerRelationshipManagementService
{
    private readonly CustomerRelationshipManagementTask _task;

    public CustomerRelationshipManagementExecuteCustomerRelationshipManagementService(CustomerRelationshipManagementTask task)
    {
        _task = task;
    }

    public Result<ExecuteCustomerRelationshipManagementResponse> ExecuteCustomerRelationshipManagement(ExecuteCustomerRelationshipManagementRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
