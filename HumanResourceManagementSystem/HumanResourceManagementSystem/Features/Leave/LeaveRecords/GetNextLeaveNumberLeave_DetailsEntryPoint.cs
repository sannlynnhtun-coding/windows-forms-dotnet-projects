using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Leave.LeaveRecords;

namespace HumanResourceManagementSystem;

public partial class Leave_Details
{
    private void NewNumber()
    {
        #region Prepare result

        var result = services.GetRequiredService<LeaveRecordsGetNextLeaveNumberService>().GetNextLeaveNumber(new());

        #endregion

        #region Configure txtleaveid

        txtleaveid.Text = result.IsSuccess ? result.Data.Id : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
