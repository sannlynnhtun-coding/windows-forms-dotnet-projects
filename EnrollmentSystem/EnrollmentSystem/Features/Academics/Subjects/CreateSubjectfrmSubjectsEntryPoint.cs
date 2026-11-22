using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Academics.Subjects;

namespace EnrollmentSystem;

public partial class frmSubjects
{
    private void tsSave_Click(object sender, EventArgs e)
    {
        #region ts Save Click

        var result = services.GetRequiredService<SubjectsCreateSubjectService>().CreateSubject(
            new(
            txtsujCode.Text,
            txtsubjDesc.Text,
            cboYear.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            tsNew_Click(sender, e);

        #endregion
    }
}
