using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.CalculateOverdueFee;

public sealed class CalculateOverdueFeeService
{
    public Result<CalculateOverdueFeeResponse> Execute(CalculateOverdueFeeRequest request)
    {
        #region Prepare result

        var result = LoanRules.Fee(request.Hours, request.Interval, request.Rate, request.Tendered);

        #endregion

        #region Return operation result

        return result.IsSuccess ? Result<CalculateOverdueFeeResponse>.Success(
            new(result.Data.Total, result.Data.Change)) : Result<CalculateOverdueFeeResponse>.ValidationError(
            result.Message);

        #endregion
    }
}
