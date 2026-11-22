using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Payroll.Payments;

namespace HumanResourceManagementSystem;

public partial class Payment_Details
{
    private void btnfind_Click(object sender, EventArgs e)
    {
        #region btnfind Click

        var result = services.GetRequiredService<PaymentsGetPaymentDetailsService>().GetPaymentDetails(
            new(txtfind.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtpayid.Text = Convert.ToString(row["Pay_Id"]);

        cmemp.Text = Convert.ToString(row["Emp_Id"]);

        dateTimePicker1.Text = Convert.ToString(row["Sal_Date"]);

        txtbasic.Text = Convert.ToString(row["Basic_Sal"]);

        txtincentive.Text = Convert.ToString(row["Incentives"]);

        txtapp.Text = Convert.ToString(row["Apprisal"]);

        txttot.Text = Convert.ToString(row["Tot_Sal"]);

        #endregion
    }
}
