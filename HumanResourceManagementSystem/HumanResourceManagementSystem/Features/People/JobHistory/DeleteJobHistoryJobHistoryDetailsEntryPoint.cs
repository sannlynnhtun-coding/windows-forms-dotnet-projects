using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.JobHistory;

namespace HumanResourceManagementSystem;

public partial class JobHistoryDetails
{
    private void btndelete_Click(object sender, EventArgs e)
    {
        #region btndelete Click

        var result = services.GetRequiredService<JobHistoryDeleteJobHistoryService>().DeleteJobHistory(
            new(
            Convert.ToString(
            cmbfind.SelectedValue)));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
