using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Shared.AcademicLookups;

namespace EnrollmentSystem;

public partial class frmEditStudent
{
    private void LoadAcademicYears()
    {
        #region Prepare resultcbo add sy

        var resultcboAddSy = services.GetRequiredService<AcademicLookupsGetAcademicYearsService>().GetAcademicYears(
            new(
            ""));

        #endregion

        #region Process conditional steps

        if (resultcboAddSy.IsSuccess)
        {
            cboAddSy.Items.Clear();

            foreach (DataRow row in resultcboAddSy.Data.Table.Rows)
                cboAddSy.Items.Add(Convert.ToString(row[1]));
        }
        else
            MessageBox.Show(resultcboAddSy.Message);

        #endregion
    }
}
