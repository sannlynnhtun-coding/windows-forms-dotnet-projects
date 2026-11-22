using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Academics.AcademicYears;

namespace EnrollmentSystem;

public partial class frmSy
{
    private void Create()
    {
        #region Prepare result

        var result = services.GetRequiredService<AcademicYearsCreateAcademicYearService>().CreateAcademicYear(
            new(
            txtsy.Text));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            frmSy_Load(this, EventArgs.Empty);

        #endregion
    }
}
