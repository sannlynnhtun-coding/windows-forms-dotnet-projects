using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.DeleteAcademicYear;

namespace EnrollmentSystem;

public partial class frmSy
{
    private void btnDelete_Click(object sender, EventArgs e)
    {
        #region btn Delete Click

        var result = services.GetRequiredService<DeleteAcademicYearService>().Execute(
            new(
            Convert.ToString(
            dtgList.CurrentRow?.Cells[0].Value) ?? ""));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            frmSy_Load(this, EventArgs.Empty);

        #endregion
    }
}
