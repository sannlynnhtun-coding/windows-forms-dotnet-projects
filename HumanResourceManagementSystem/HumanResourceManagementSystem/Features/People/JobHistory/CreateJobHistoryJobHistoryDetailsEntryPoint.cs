using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.JobHistory;

namespace HumanResourceManagementSystem;

public partial class JobHistoryDetails
{
    private void btnadd_Click(object sender, EventArgs e)
    {
        #region btnadd Click

        var result = services.GetRequiredService<JobHistoryCreateJobHistoryService>().CreateJobHistory(
            new(
            txtjbhid.Text,
            Convert.ToString(cmbemp.SelectedValue),
            datejbhjoing.Value,
            datejbhresign.Value,
            txtjbtitle.Text,
            txtcomment.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
