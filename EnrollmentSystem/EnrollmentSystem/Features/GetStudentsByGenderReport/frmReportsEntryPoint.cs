using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetStudentsByGenderReport;

namespace EnrollmentSystem;

public partial class frmReports
{
    private void Button1_Click(object sender, EventArgs e)
    {
        #region Button1 Click

        var result = services.GetRequiredService<GetStudentsByGenderReportService>().Execute(
            new(
            cboLevel.Text,
            cbosy.Text,
            cbo_section.Text));

        if (result.IsSuccess)
            Render(result.Data.Table, "studentbygender");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
