using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Leave.LeaveRecords;

namespace HumanResourceManagementSystem;

public partial class Leave_Details
{
    private void btnadd_Click(object sender, EventArgs e)
    {
        #region btnadd Click

        var result = services.GetRequiredService<LeaveRecordsCreateLeaveService>().CreateLeave(
            new(
            txtleaveid.Text,
            Convert.ToString(cmbemp.SelectedValue),
            dateTimePicker1.Value,
            dateTimePicker2.Value,
            cmbtype.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
