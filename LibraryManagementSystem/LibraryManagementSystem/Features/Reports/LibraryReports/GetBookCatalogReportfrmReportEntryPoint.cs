using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmReport
{
    private void btnListBooks_Click(object sender, EventArgs e)
    {
        #region btn List Books Click

        var result = catalog.GetBookCatalogReport(new());

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        rdoDaily.Checked = false;

        rdoWeekly.Checked = false;

        rdoMonthly.Checked = false;

        Render(result.Data.Table, "ListofBooks");

        #endregion
    }
}
