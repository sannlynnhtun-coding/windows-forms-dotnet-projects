using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.Attendance;

namespace HumanResourceManagementSystem;

public partial class Attendance_Details
{
    private void RefreshList()
    {
        #region Prepare result

        var result = services.GetRequiredService<AttendanceGetAttendanceService>().GetAttendance(new());

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            dataGridView1.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
