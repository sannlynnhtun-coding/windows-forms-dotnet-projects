using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Students.StudentRecords;

namespace EnrollmentSystem;

public partial class frmEditStudent
{
    private void dtpDbirth_ValueChanged(object sender, EventArgs e)
    {
        #region dtp Dbirth Value Changed

        var result = services.GetRequiredService<StudentRecordsCalculateStudentAgeService>().CalculateStudentAge(
            new(
            dtpDbirth.Value));

        txtAge.Text = result.IsSuccess ? result.Data.Age.ToString() : "";

        #endregion
    }
}
