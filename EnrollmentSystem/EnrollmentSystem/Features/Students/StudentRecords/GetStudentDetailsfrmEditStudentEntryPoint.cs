using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Students.StudentRecords;

namespace EnrollmentSystem;

public partial class frmEditStudent
{
    private void txtStudentId_TextChanged(object sender, EventArgs e)
    {
        #region txt Student Id Text Changed

        if (txtStudentId.Text.IsNullOrEmpty())
            return;

        LoadAcademicYears();

        var result = services.GetRequiredService<StudentRecordsGetStudentDetailsService>().GetStudentDetails(
            new(
            txtStudentId.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtFName.Text = Convert.ToString(row["FNAME"]);

        txtLName.Text = Convert.ToString(row["LNAME"]);

        txtMName.Text = Convert.ToString(row["MNAME"]);

        txtAddress.Text = Convert.ToString(row["HOME_ADD"]);

        txtguardian.Text = Convert.ToString(row["GUARDIAN"]);

        txtguardianadd.Text = Convert.ToString(row["GUARDIAN_ADD"]);

        txtguardiantel.Text = Convert.ToString(row["GUARDIAN_TEL"]);

        txtPBirth.Text = Convert.ToString(row["BPLACE"]);

        txtAge.Text = Convert.ToString(row["AGE"]);

        txtWeigth.Text = Convert.ToString(row["WEIGTH"]);

        txtHeight.Text = Convert.ToString(row["HEIGTH"]);

        txtLastSchoolAttend.Text = Convert.ToString(row["LASTSCHOOLATTEND"]);

        dtpDbirth.Value = Convert.ToDateTime(row["BDAY"]);

        rdoMale.Checked = Convert.ToString(row["SEX"]) != "FEMALE";

        rdoFemale.Checked = !rdoMale.Checked;

        chkBirthCert.Checked = string.Equals(Convert.ToString(row["NSO"]), "Yes", StringComparison.OrdinalIgnoreCase);

        chkPic.Checked = string.Equals(Convert.ToString(row["PICID"]), "Yes", StringComparison.OrdinalIgnoreCase);

        chkReportCard.Checked = string.Equals(
            Convert.ToString(row["REPORTCARD"]),
            "Yes",
            StringComparison.OrdinalIgnoreCase);

        chkCertification.Checked = string.Equals(
            Convert.ToString(row["CERTIFICATE_OF_TRANSFER"]),
            "Yes",
            StringComparison.OrdinalIgnoreCase);

        #endregion
    }
}
