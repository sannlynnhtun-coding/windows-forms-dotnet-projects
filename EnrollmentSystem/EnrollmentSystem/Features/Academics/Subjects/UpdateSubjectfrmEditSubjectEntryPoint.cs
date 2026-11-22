using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Academics.Subjects;

namespace EnrollmentSystem;

public partial class frmEditSubject
{
    private void tsSave_Click(object sender, EventArgs e)
    {
        #region ts Save Click

        var result = services.GetRequiredService<SubjectsUpdateSubjectService>().UpdateSubject(
            new(
            txtSubjectID.Text,
            txtsujCode.Text,
            txtsubjDesc.Text,
            cboYear.Text));

        MessageBox.Show(result.Message);

        #endregion
    }
}
