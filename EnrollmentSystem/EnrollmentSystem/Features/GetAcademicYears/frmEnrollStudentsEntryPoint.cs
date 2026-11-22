using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetAcademicYears;
using EnrollmentSystem.Features.GetLevels;

namespace EnrollmentSystem;

public partial class frmEnrollStudents
{
    private void LoadChoices()
    {
        #region Apply operation changes

        loading = true;

        #endregion

        #region Prepare operation data

        var resultcbosy = services.GetRequiredService<GetAcademicYearsService>().Execute(new(""));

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

        #region Prepare operation data

        var resultcboLevel = services.GetRequiredService<GetLevelsService>().Execute(new(""));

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

        #region Apply operation changes

        loading = false;

        cboLevel_SelectedValueChanged(this, EventArgs.Empty);

        #endregion
    }
}
