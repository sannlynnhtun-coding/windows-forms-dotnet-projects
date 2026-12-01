namespace QRCodeBarcode.Features.Utilities.QRCodeBarcode;

public sealed class QRCodeBarcodeExecuteQRCodeBarcodeService
{
    private readonly QRCodeBarcodeTask _task;

    public QRCodeBarcodeExecuteQRCodeBarcodeService(QRCodeBarcodeTask task)
    {
        _task = task;
    }

    public Result<ExecuteQRCodeBarcodeResponse> ExecuteQRCodeBarcode(ExecuteQRCodeBarcodeRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
