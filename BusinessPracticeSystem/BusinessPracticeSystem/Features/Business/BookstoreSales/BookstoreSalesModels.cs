using BusinessPracticeSystem.Shared.Stock;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

#region Immutable bookstore workflow contracts

public sealed record BookstoreBook(
    string ProductId,
    string Sku,
    string Title,
    string Author,
    string? Isbn,
    string? Publisher,
    decimal Price,
    long Revision,
    decimal Copies,
    bool Active);

public sealed record BookstoreSaleLine(string ProductId, long PriceRevision, decimal Quantity);

public sealed record ShowBookstoreSalesRequest(string ScopeId, string Search = "");

public sealed record ShowBookstoreSalesResponse(IReadOnlyList<BookstoreBook> Books);

public sealed record SaveBookstoreBookRequest(
    string ScopeId,
    string OperationId,
    string? ProductId,
    long ExpectedRevision,
    string Sku,
    string Title,
    string Author,
    string? Isbn,
    string? Publisher,
    decimal Price,
    bool Active);

public sealed record SaveBookstoreBookResponse(string ProductId, long Revision);

public sealed record ReceiveBookstoreStockRequest(
    string ScopeId,
    string OperationId,
    string ProductId,
    decimal Quantity);

public sealed record ReceiveBookstoreStockResponse(string ProductId, decimal Copies, string OperationId);

public sealed record CompleteBookstoreSaleRequest(
    string ScopeId,
    string OperationId,
    IReadOnlyList<BookstoreSaleLine> Lines,
    decimal TaxRate,
    decimal Tender,
    DateOnly BusinessDate);

public sealed record CompleteBookstoreSaleResponse(SaleReceipt Receipt);

public sealed record GetBookstoreSalesRequest(string ScopeId, DateOnly? BusinessDate = null);

public sealed record GetBookstoreSalesResponse(IReadOnlyList<SaleReceipt> Receipts);

#endregion
