using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Enrollment.StudentEnrollment;

namespace EnrollmentSystem;

public partial class frmEnrollStudents
{
    private void btnSave_Click(object sender, EventArgs e)
    {
        #region btn Save Click

        var result = services.GetRequiredService<StudentEnrollmentEnrollStudentService>().EnrollStudent(
            new(
            studentId,
            cboLevel.Text,
            cbosection.Text,
            cbosy.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnClear_Click(sender, e);

        #endregion
    }
}
