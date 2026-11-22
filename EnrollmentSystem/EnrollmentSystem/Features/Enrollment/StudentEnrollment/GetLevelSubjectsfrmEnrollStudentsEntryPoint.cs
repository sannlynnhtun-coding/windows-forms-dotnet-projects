using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Enrollment.StudentEnrollment;

namespace EnrollmentSystem;

public partial class frmEnrollStudents
{
    private void LoadSubjects()
    {
        #region Prepare result

        var result = services.GetRequiredService<StudentEnrollmentGetLevelSubjectsService>().GetLevelSubjects(
            new(
            cboLevel.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            dtgSubject.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
