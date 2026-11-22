using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.GetNextAttendanceNumber;

namespace HumanResourceManagementSystem;

public partial class Attendance_Details
{
    private void NewNumber()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<GetNextAttendanceNumberService>().Execute(new());

        #endregion

        #region Apply operation changes

        txtattid.Text = result.IsSuccess ? result.Data.Id : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
