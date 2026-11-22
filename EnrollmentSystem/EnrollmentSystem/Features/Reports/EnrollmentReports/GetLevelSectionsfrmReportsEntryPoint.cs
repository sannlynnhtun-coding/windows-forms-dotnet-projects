using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Shared.AcademicLookups;

namespace EnrollmentSystem;

public partial class frmReports
{
    private void LoadSections()
    {
        #region Prepare resultcbo section

        var resultcbo_section = services.GetRequiredService<AcademicLookupsGetLevelSectionsService>().GetLevelSections(
            new(
            cboLevel.Text));

        #endregion

        #region Process conditional steps

        if (resultcbo_section.IsSuccess)
        {
            cbo_section.Items.Clear();

            foreach (DataRow row in resultcbo_section.Data.Table.Rows)
                cbo_section.Items.Add(Convert.ToString(row[0]));
        }
        else
            MessageBox.Show(resultcbo_section.Message);

        #endregion
    }
}
