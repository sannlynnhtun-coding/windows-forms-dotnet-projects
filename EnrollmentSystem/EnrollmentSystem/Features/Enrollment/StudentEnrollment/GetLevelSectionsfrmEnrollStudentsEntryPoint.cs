using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Shared.AcademicLookups;

namespace EnrollmentSystem;

public partial class frmEnrollStudents
{
    private void LoadSections()
    {
        #region Prepare resultcbosection

        var resultcbosection = services.GetRequiredService<AcademicLookupsGetLevelSectionsService>().GetLevelSections(
            new(
            cboLevel.Text));

        #endregion

        #region Process conditional steps

        if (resultcbosection.IsSuccess)
        {
            cbosection.Items.Clear();

            foreach (DataRow row in resultcbosection.Data.Table.Rows)
                cbosection.Items.Add(Convert.ToString(row[0]));
        }
        else
            MessageBox.Show(resultcbosection.Message);

        #endregion
    }
}
