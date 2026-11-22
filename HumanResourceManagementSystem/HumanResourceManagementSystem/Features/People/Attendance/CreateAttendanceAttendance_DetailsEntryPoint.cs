using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.Attendance;

namespace HumanResourceManagementSystem;

public partial class Attendance_Details
{
    private void btnadd_Click(object sender, EventArgs e)
    {
        #region btnadd Click

        var result = services.GetRequiredService<AttendanceCreateAttendanceService>().CreateAttendance(
            new(
            txtattid.Text,
            Convert.ToString(cmbemp.SelectedValue),
            dateTimePicker1.Value,
            cmbsta.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
