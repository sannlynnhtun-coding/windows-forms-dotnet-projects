using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Students.StudentRecords;

namespace EnrollmentSystem;

public partial class frmAddStudent
{
    private void tsSave_Click(object sender, EventArgs e)
    {
        #region ts Save Click

        var result = services.GetRequiredService<StudentRecordsCreateStudentService>().CreateStudent(
            new(
            txtStudentId.Text,
            txtFName.Text,
            txtLName.Text,
            txtMName.Text,
            rdoMale.Checked ? "MALE" : "FEMALE",
            dtpDbirth.Value,
            txtPBirth.Text,
            txtAddress.Text,
            txtguardian.Text,
            txtguardianadd.Text,
            txtguardiantel.Text,
            txtLastSchoolAttend.Text,
            txtHeight.Text,
            txtWeigth.Text,
            chkBirthCert.Checked,
            chkPic.Checked,
            chkReportCard.Checked,
            chkCertification.Checked));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            tsNew_Click(sender, e);

        #endregion
    }
}
