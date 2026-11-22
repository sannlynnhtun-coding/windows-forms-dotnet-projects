using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Payroll.Payments;

namespace HumanResourceManagementSystem;

public partial class Payment_Details
{
    private void Calculate()
    {
        #region Prepare result

        var result = services.GetRequiredService<PaymentsCalculatePaymentService>().CalculatePayment(
            new(
            txtbasic.Text,
            txtincentive.Text,
            txtapp.Text));

        #endregion

        #region Configure txttot

        txttot.Text = result.IsSuccess ? result.Data.Total.ToString() : "";

        #endregion
    }
}
