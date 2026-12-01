using System;
using System.Data;
using System.Linq;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Payroll.Payments;

public sealed class PaymentsCalculatePaymentService()
{
    public Result<CalculatePaymentResponse> CalculatePayment(CalculatePaymentRequest request)
    {
        #region Calculate Payment

        try
        {
            var result = PaymentRules.Total(request.Basic, request.Incentive, request.Appraisal);

            return result.IsSuccess ? Result<CalculatePaymentResponse>.Success(new(result.Data)) : Result<CalculatePaymentResponse>.ValidationError(
                result.Message);
        }
        catch (Exception ex)
        {
            return Result<CalculatePaymentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
