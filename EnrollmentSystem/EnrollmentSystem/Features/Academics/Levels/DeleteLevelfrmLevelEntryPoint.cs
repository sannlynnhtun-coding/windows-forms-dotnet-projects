using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Academics.Levels;

namespace EnrollmentSystem;

public partial class frmLevel
{
    private void btnDelete_Click(object sender, EventArgs e)
    {
        #region btn Delete Click

        var result = services.GetRequiredService<LevelsDeleteLevelService>().DeleteLevel(
            new(
            Convert.ToString(
            dtgList.CurrentRow?.Cells[0].Value) ?? ""));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            frmLevel_Load(this, EventArgs.Empty);

        #endregion
    }
}
