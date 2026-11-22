using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Students.StudentRecords;

namespace EnrollmentSystem;

public partial class frmAddStudent
{
    private void tsNew_Click(object sender, EventArgs e)
    {
        #region ts New Click

        GroupBox1.ClearInputFields();

        rdoMale.Checked = true;

        chkBirthCert.Checked = false;

        chkPic.Checked = false;

        chkReportCard.Checked = false;

        chkCertification.Checked = false;

        LoadAcademicYears();

        var result = services.GetRequiredService<StudentRecordsGetNextStudentNumberService>().GetNextStudentNumber(
            new());

        txtStudentId.Text = result.IsSuccess ? result.Data.Id : "";

        if (result.IsError)
            MessageBox.Show(result.Message);

        dtpDbirth_ValueChanged(sender, e);

        #endregion
    }
}
