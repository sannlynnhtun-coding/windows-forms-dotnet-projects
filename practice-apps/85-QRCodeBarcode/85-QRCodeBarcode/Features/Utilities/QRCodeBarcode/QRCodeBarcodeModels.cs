namespace QRCodeBarcode.Features.Utilities.QRCodeBarcode;

public sealed record QRCodeBarcodeRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowQRCodeBarcodeRequest;

public sealed record ShowQRCodeBarcodeResponse(
    IReadOnlyList<QRCodeBarcodeRecordDto> Records);

public sealed record ExecuteQRCodeBarcodeRequest(
    string RecordId,
    int Units);

public sealed record ExecuteQRCodeBarcodeResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
