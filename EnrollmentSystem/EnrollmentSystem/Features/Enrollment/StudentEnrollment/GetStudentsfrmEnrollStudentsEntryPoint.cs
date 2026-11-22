using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Shared.StudentLookups;

namespace EnrollmentSystem;

public partial class frmEnrollStudents
{
    private void txtsearch_TextChanged(object sender, EventArgs e)
    {
        #region txtsearch Text Changed

        var result = services.GetRequiredService<StudentLookupsGetStudentsService>().GetStudents(new(txtsearch.Text));

        if (result.IsSuccess)
            dtgList.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
