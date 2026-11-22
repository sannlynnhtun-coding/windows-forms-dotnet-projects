using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Payroll.Payments;

namespace HumanResourceManagementSystem;

public partial class Payment_Details
{
    private void btncheck_Click(object sender, EventArgs e)
    {
        #region btncheck Click

        var result = services.GetRequiredService<PaymentsGetEmployeePayDetailsService>().GetEmployeePayDetails(
            new(
            Convert.ToString(
            cmemp.SelectedValue)));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtempname.Text = Convert.ToString(row["Full_Name"]);

        txtbasic.Text = Convert.ToString(row["Basic_Sal"]);

        txtdesig.Text = Convert.ToString(row["Designation"]);

        #endregion
    }
}
