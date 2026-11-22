using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Academics.Sections;

namespace EnrollmentSystem;

public partial class frmSection
{
    private void btnDelete_Click(object sender, EventArgs e)
    {
        #region btn Delete Click

        var result = services.GetRequiredService<SectionsDeleteSectionService>().DeleteSection(
            new(
            Convert.ToString(
            dtgList.CurrentRow?.Cells[0].Value) ?? ""));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            frmSection_Load(this, EventArgs.Empty);

        #endregion
    }
}
