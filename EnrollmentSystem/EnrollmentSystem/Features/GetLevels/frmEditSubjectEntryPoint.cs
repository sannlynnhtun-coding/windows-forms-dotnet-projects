using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetAcademicYears;
using EnrollmentSystem.Features.GetLevels;

namespace EnrollmentSystem;

public partial class frmEditSubject
{
    private void LoadChoices()
    {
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

        var resultcboYear = services.GetRequiredService<GetLevelsService>().Execute(new(""));

        #endregion

        #region Process conditional steps

        if (resultcboYear.IsSuccess)
        {
            cboYear.Items.Clear();

            foreach (DataRow row in resultcboYear.Data.Table.Rows)
                cboYear.Items.Add(Convert.ToString(row[1]));
        }
        else
            MessageBox.Show(resultcboYear.Message);

        #endregion
    }
}
