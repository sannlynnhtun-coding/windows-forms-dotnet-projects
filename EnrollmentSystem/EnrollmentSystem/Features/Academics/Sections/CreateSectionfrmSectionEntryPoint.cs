using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Academics.Sections;

namespace EnrollmentSystem;

public partial class frmSection
{
    private void Create()
    {
        #region Prepare result

        var result = services.GetRequiredService<SectionsCreateSectionService>().CreateSection(
            new(
            txtSection.Text,
            cboLevel.Text));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            frmSection_Load(this, EventArgs.Empty);

        #endregion
    }
}
