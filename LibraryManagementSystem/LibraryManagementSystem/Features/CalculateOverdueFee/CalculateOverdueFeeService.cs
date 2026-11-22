using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.CalculateOverdueFee;

public sealed class CalculateOverdueFeeService
{
    public Result<CalculateOverdueFeeResponse> Execute(CalculateOverdueFeeRequest request)
    {
        #region Calculate Overdue Fee

        var result = LoanRules.Fee(request.Hours, request.Interval, request.Rate, request.Tendered);

        return result.IsSuccess ? Result<CalculateOverdueFeeResponse>.Success(
            new(result.Data.Total, result.Data.Change)) : Result<CalculateOverdueFeeResponse>.ValidationError(
            result.Message);

        #endregion
    }
}
