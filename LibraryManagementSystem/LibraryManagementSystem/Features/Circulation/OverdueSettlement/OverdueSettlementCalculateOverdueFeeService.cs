using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Circulation.OverdueSettlement;

public sealed class OverdueSettlementCalculateOverdueFeeService
{
    public Result<CalculateOverdueFeeResponse> CalculateOverdueFee(CalculateOverdueFeeRequest request)
    {
        #region Prepare result

        var result = OverdueFeePolicy.Fee(request.Hours, request.Interval, request.Rate, request.Tendered);

        #endregion

        #region Return operation result

        return result.IsSuccess ? Result<CalculateOverdueFeeResponse>.Success(
            new(result.Data.Total, result.Data.Change)) : Result<CalculateOverdueFeeResponse>.ValidationError(
            result.Message);

        #endregion
    }
}
