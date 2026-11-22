using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetLevelSubjects;

namespace EnrollmentSystem;

public partial class frmEnrollStudents
{
    private void LoadSubjects()
    {
        #region Prepare result

        var result = services.GetRequiredService<GetLevelSubjectsService>().Execute(new(cboLevel.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            FormUi.Bind(dtgSubject, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
