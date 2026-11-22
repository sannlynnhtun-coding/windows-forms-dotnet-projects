using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.UpdateAcademicYear;

namespace EnrollmentSystem;

public partial class frmSy
{
    private void UpdateRecord()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<UpdateAcademicYearService>().Execute(new(id, txtsy.Text));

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
