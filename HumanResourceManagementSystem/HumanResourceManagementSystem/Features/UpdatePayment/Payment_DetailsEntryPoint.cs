using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.UpdatePayment;

namespace HumanResourceManagementSystem;

public partial class Payment_Details
{
    private void btnupdate_Click(object sender, EventArgs e)
    {
        #region btnupdate Click

        var result = services.GetRequiredService<UpdatePaymentService>().Execute(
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
