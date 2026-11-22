using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetEnrollmentChartReport;

namespace EnrollmentSystem;

public partial class frmReports
{
    private void Button2_Click(object sender, EventArgs e)
    {
        #region Prepare result

        var result = services.GetRequiredService<GetEnrollmentChartReportService>().Execute(new());

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            Render(result.Data.Table, "chart");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
