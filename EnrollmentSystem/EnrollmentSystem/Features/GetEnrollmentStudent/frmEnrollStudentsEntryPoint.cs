using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetEnrollmentStudent;

namespace EnrollmentSystem;

public partial class frmEnrollStudents
{
    private void dtgList_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtg List Cell Click

        if (e.RowIndex < 0)
            return;

        studentId = Convert.ToString(dtgList.Rows[e.RowIndex].Cells[0].Value);

        var result = services.GetRequiredService<GetEnrollmentStudentService>().Execute(new(studentId));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtFullname.Text = Convert.ToString(row["FullName"]);

        txtLevel.Text = Convert.ToString(row["LEVEL"]);

        txtSection.Text = Convert.ToString(row["SECTION"]);

        LoadChoices();

        #endregion
    }
}
