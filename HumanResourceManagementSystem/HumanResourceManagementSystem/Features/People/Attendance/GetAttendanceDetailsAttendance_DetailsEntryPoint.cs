using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.Attendance;

namespace HumanResourceManagementSystem;

public partial class Attendance_Details
{
    private void btnfind_Click(object sender, EventArgs e)
    {
        #region btnfind Click

        var result = services.GetRequiredService<AttendanceGetAttendanceDetailsService>().GetAttendanceDetails(
            new(
            txtfind.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtattid.Text = Convert.ToString(row["Att_Id"]);

        cmbemp.Text = Convert.ToString(row["Emp_Id"]);

        dateTimePicker1.Text = Convert.ToString(row["Date_Time"]);

        cmbsta.Text = Convert.ToString(row["Status"]);

        #endregion
    }
}
