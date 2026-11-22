using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.JobHistory;

namespace HumanResourceManagementSystem;

public partial class JobHistoryDetails
{
    private void btnupdate_Click(object sender, EventArgs e)
    {
        #region btnupdate Click

        var result = services.GetRequiredService<JobHistoryUpdateJobHistoryService>().UpdateJobHistory(
            new(
            datejbhjoing.Value,
            datejbhresign.Value,
            txtjbtitle.Text,
            txtcomment.Text,
            txtjbhid.Text,
            Convert.ToString(cmbemp.SelectedValue)));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
