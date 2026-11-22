using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.Leave.LeaveApplications;

namespace LeaveManagementSystem;

public partial class frmApplyLeave
{
    private void btn_new_Click(object sender, EventArgs e)
    {
        #region btn new Click

        this.ClearInputFields();

        rdowithPay.Checked = false;

        rdoWithoutPay.Checked = false;

        dtpTimeFrom.Format = DateTimePickerFormat.Time;
        dtpTimeFrom.ShowUpDown = true;

        dtpTimeTo.Format = DateTimePickerFormat.Time;
        dtpTimeTo.ShowUpDown = true;

        var result = services.GetRequiredService<LeaveApplicationsGetNextLeaveNumberService>().GetNextLeaveNumber(new());

        lblcode.Text = result.IsSuccess ? result.Data.Id : "";

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
