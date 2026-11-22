using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.UpdateLeave;

namespace HumanResourceManagementSystem;

public partial class Leave_Details
{
    private void btnupdate_Click(object sender, EventArgs e)
    {
        #region btnupdate Click

        var result = services.GetRequiredService<UpdateLeaveService>().Execute(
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
