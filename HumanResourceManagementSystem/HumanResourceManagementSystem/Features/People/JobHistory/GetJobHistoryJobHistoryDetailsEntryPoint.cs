using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.JobHistory;

namespace HumanResourceManagementSystem;

public partial class JobHistoryDetails
{
    private void RefreshList()
    {
        #region Prepare result

        var result = services.GetRequiredService<JobHistoryGetJobHistoryService>().GetJobHistory(new());

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            GridView1.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
