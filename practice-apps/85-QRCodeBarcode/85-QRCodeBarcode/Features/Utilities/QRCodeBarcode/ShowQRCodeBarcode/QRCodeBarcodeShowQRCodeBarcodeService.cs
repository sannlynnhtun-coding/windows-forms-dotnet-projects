using QRCodeBarcode.Shared.Database;

namespace QRCodeBarcode.Features.Utilities.QRCodeBarcode;

public sealed class QRCodeBarcodeShowQRCodeBarcodeService
{
    private readonly QRCodeBarcodeDatabase _database;

    public QRCodeBarcodeShowQRCodeBarcodeService(QRCodeBarcodeDatabase database)
    {
        _database = database;
    }

    public Result<ShowQRCodeBarcodeResponse> ShowQRCodeBarcode(ShowQRCodeBarcodeRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<QRCodeBarcodeRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new QRCodeBarcodeRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowQRCodeBarcodeResponse>.Success(new ShowQRCodeBarcodeResponse(records));
    }
}
