using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.GetAttendance;

namespace HumanResourceManagementSystem;

public partial class Attendance_Details
{
    private void RefreshList()
    {
        #region Refresh List

        var result = services.GetRequiredService<GetAttendanceService>().Execute(new());

        if (result.IsSuccess)
            FormUi.Bind(dataGridView1, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
