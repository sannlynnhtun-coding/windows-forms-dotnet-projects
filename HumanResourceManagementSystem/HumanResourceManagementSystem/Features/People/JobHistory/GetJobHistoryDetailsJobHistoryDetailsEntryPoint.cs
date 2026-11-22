using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.JobHistory;

namespace HumanResourceManagementSystem;

public partial class JobHistoryDetails
{
    private void btnfind_Click(object sender, EventArgs e)
    {
        #region btnfind Click

        var result = services.GetRequiredService<JobHistoryGetJobHistoryDetailsService>().GetJobHistoryDetails(
            new(
            Convert.ToString(
            cmbfind.SelectedValue)));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtjbhid.Text = Convert.ToString(row["Jh_ID"]);

        cmbemp.Text = Convert.ToString(row["Emp_Id"]);

        datejbhjoing.Text = Convert.ToString(row["Jh_Joingdate"]);

        datejbhresign.Text = Convert.ToString(row["jh_Resigndate"]);

        txtjbtitle.Text = Convert.ToString(row["jh_jobtitle"]);

        txtcomment.Text = Convert.ToString(row["jh_comment"]);

        #endregion
    }
}
