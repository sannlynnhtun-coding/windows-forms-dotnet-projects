using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Features.Payroll.Payments;

#region CalculatePayment contracts

public sealed record CalculatePaymentRequest(string Basic, string Incentive, string Appraisal);

public sealed record CalculatePaymentResponse(decimal Total);

#endregion

#region CreatePayment contracts

public sealed record CreatePaymentRequest(
    string PAYID,
    string EMPID,
    DateTime SALDATE,
    string BASICSAL,
    string INCENTIVES,
    string APPRISAL);

public sealed record CreatePaymentResponse(int AffectedRows);

#endregion

#region DeletePayment contracts

public sealed record DeletePaymentRequest(string PAYID);

public sealed record DeletePaymentResponse(int AffectedRows);

#endregion

#region FindPayments contracts

public sealed record FindPaymentsRequest(string PAYID);

public sealed record FindPaymentsResponse(DataTable Table);

#endregion

#region GetEmployeePayDetails contracts

public sealed record GetEmployeePayDetailsRequest(string Search);

public sealed record GetEmployeePayDetailsResponse(DataTable Table);

#endregion

#region GetPaymentDetails contracts

public sealed record GetPaymentDetailsRequest(string Search);

public sealed record GetPaymentDetailsResponse(DataTable Table);

#endregion

#region GetPayments contracts

public sealed record GetPaymentsRequest();

public sealed record GetPaymentsResponse(DataTable Table);

#endregion

#region UpdatePayment contracts

public sealed record UpdatePaymentRequest(
    string PAYID,
    string EMPID,
    DateTime SALDATE,
    string BASICSAL,
    string INCENTIVES,
    string APPRISAL);

public sealed record UpdatePaymentResponse(int AffectedRows);

#endregion
