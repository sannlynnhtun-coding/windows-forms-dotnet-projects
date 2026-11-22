using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Shared.AcademicLookups;

namespace EnrollmentSystem;

public partial class frmEnrollStudents
{
    private void LoadChoices()
    {
        #region Configure loading

        loading = true;

        #endregion

        #region Prepare resultcbosy

        var resultcbosy = services.GetRequiredService<AcademicLookupsGetAcademicYearsService>().GetAcademicYears(
            new(""));

        #endregion

        #region Process conditional steps

        if (resultcbosy.IsSuccess)
        {
            cbosy.Items.Clear();

            foreach (DataRow row in resultcbosy.Data.Table.Rows)
                cbosy.Items.Add(Convert.ToString(row[1]));
        }
        else
            MessageBox.Show(resultcbosy.Message);

        #endregion

        #region Prepare resultcbo level

        var resultcboLevel = services.GetRequiredService<AcademicLookupsGetLevelsService>().GetLevels(new(""));

        #endregion

        #region Process conditional steps

        if (resultcboLevel.IsSuccess)
        {
            cboLevel.Items.Clear();

            foreach (DataRow row in resultcboLevel.Data.Table.Rows)
                cboLevel.Items.Add(Convert.ToString(row[1]));
        }
        else
            MessageBox.Show(resultcboLevel.Message);

        #endregion

        #region Configure loading

        loading = false;

        cboLevel_SelectedValueChanged(this, EventArgs.Empty);

        #endregion
    }
}
