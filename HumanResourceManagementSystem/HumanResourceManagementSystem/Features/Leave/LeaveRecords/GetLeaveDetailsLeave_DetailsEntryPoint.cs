using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Leave.LeaveRecords;

namespace HumanResourceManagementSystem;

public partial class Leave_Details
{
    private void btnfind_Click(object sender, EventArgs e)
    {
        #region btnfind Click

        var result = services.GetRequiredService<LeaveRecordsGetLeaveDetailsService>().GetLeaveDetails(
            new(txtfind.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtleaveid.Text = Convert.ToString(row["Leave_Id"]);

        cmbemp.Text = Convert.ToString(row["Emp_Id"]);

        dateTimePicker1.Text = Convert.ToString(row["App_Date"]);

        dateTimePicker2.Text = Convert.ToString(row["Res_Date"]);

        cmbtype.Text = Convert.ToString(row["Type"]);

        #endregion
    }
}
