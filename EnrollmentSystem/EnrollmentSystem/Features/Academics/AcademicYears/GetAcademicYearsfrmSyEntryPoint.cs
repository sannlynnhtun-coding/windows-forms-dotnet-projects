using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Shared.AcademicLookups;

namespace EnrollmentSystem;

public partial class frmSy
{
    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        #region txt Search Text Changed

        var result = services.GetRequiredService<AcademicLookupsGetAcademicYearsService>().GetAcademicYears(
            new(
            txtSearch.Text));

        if (result.IsSuccess)
            dtgList.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
