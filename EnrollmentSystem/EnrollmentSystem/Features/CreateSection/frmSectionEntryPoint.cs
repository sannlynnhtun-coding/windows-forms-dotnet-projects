using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.CreateSection;

namespace EnrollmentSystem;

public partial class frmSection
{
    private void Create()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<CreateSectionService>().Execute(new(txtSection.Text, cboLevel.Text));

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            frmSection_Load(this, EventArgs.Empty);

        #endregion
    }
}
