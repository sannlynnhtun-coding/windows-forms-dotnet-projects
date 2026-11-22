using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Students.StudentRecords;

namespace EnrollmentSystem;

public partial class frmListofStudents
{
    private void tsDelete_Click(object sender, EventArgs e)
    {
        #region ts Delete Click

        var result = services.GetRequiredService<StudentRecordsDeleteStudentService>().DeleteStudent(
            new(
            Convert.ToString(
            dtgList.CurrentRow?.Cells[0].Value) ?? ""));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            tsFind_Click(sender, e);

        #endregion
    }
}
