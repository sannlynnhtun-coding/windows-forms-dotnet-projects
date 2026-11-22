using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.CreateAcademicYear;

namespace EnrollmentSystem;

public partial class frmSy
{
    private void Create()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<CreateAcademicYearService>().Execute(new(txtsy.Text));

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            frmSy_Load(this, EventArgs.Empty);

        #endregion
    }
}
