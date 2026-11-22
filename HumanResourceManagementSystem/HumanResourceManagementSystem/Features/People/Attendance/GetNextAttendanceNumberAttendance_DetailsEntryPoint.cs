using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.Attendance;

namespace HumanResourceManagementSystem;

public partial class Attendance_Details
{
    private void NewNumber()
    {
        #region Prepare result

        var result = services.GetRequiredService<AttendanceGetNextAttendanceNumberService>().GetNextAttendanceNumber(
            new());

        #endregion

        #region Configure txtattid

        txtattid.Text = result.IsSuccess ? result.Data.Id : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
