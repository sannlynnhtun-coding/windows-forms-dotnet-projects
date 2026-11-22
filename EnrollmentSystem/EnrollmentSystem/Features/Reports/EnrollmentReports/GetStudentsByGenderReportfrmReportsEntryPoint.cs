using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Reports.EnrollmentReports;

namespace EnrollmentSystem;

public partial class frmReports
{
    private void Button1_Click(object sender, EventArgs e)
    {
        #region Prepare result

        var result = services
            .GetRequiredService<EnrollmentReportsGetStudentsByGenderReportService>()
            .GetStudentsByGenderReport(
            new(
            cboLevel.Text,
            cbosy.Text,
            cbo_section.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            Render(result.Data.Table, "studentbygender");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
