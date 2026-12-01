namespace InvoiceGenerator.Features.Business.InvoiceGenerator;

public sealed class InvoiceGeneratorExecuteInvoiceGeneratorService
{
    private readonly InvoiceGeneratorTask _task;

    public InvoiceGeneratorExecuteInvoiceGeneratorService(InvoiceGeneratorTask task)
    {
        _task = task;
    }

    public Result<ExecuteInvoiceGeneratorResponse> ExecuteInvoiceGenerator(ExecuteInvoiceGeneratorRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
