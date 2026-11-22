using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetAcademicYears;

namespace EnrollmentSystem;

public partial class frmEditStudent
{
    private void LoadAcademicYears()
    {
        #region Load Academic Years

        var resultcboAddSy = services.GetRequiredService<GetAcademicYearsService>().Execute(new(""));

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
