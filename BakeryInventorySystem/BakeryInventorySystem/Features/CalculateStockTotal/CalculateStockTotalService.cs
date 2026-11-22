using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.CalculateStockTotal;

public sealed class CalculateStockTotalService()
{
    public Result<CalculateStockTotalResponse> Execute(CalculateStockTotalRequest request)
    {
        #region Calculate Stock Total

        try
        {
            var result = StockRules.Total(request.Price, request.Quantity);

            return result.IsSuccess ? Result<CalculateStockTotalResponse>.Success(
                new(
                result.Data,
                int.TryParse(request.AvailableQuantity, out int available)
                    && int.TryParse(request.Quantity, out int quantity) ? available - quantity : null)) : Result<CalculateStockTotalResponse>.ValidationError(
                        result.Message);
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CalculateStockTotalResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CalculateStockTotalResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
