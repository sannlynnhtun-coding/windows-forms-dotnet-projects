using InvoiceGenerator.Shared.Database;

namespace InvoiceGenerator.Features.Business.InvoiceGenerator;

public sealed class InvoiceGeneratorShowInvoiceGeneratorService
{
    private readonly InvoiceGeneratorDatabase _database;

    public InvoiceGeneratorShowInvoiceGeneratorService(InvoiceGeneratorDatabase database)
    {
        _database = database;
    }

    public Result<ShowInvoiceGeneratorResponse> ShowInvoiceGenerator(ShowInvoiceGeneratorRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<InvoiceGeneratorItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new InvoiceGeneratorItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowInvoiceGeneratorResponse>.Success(new ShowInvoiceGeneratorResponse(items));
    }
}
