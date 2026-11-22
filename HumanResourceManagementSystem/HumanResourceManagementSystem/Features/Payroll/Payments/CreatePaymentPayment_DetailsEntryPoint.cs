using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Payroll.Payments;

namespace HumanResourceManagementSystem;

public partial class Payment_Details
{
    private void btnadd_Click(object sender, EventArgs e)
    {
        #region btnadd Click

        var result = services.GetRequiredService<PaymentsCreatePaymentService>().CreatePayment(
            new(
            txtpayid.Text,
            Convert.ToString(cmemp.SelectedValue),
            dateTimePicker1.Value,
            txtbasic.Text,
            txtincentive.Text,
            txtapp.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
