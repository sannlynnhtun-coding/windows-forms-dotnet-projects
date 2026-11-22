using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Academics.Subjects;

namespace EnrollmentSystem;

public partial class frmListofSubject
{
    private void tsDelete_Click(object sender, EventArgs e)
    {
        #region ts Delete Click

        var result = services.GetRequiredService<SubjectsDeleteSubjectService>().DeleteSubject(
            new(
            Convert.ToString(
            dtgList.CurrentRow?.Cells[0].Value) ?? ""));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            ToolStripButton1_Click(sender, e);

        #endregion
    }
}
