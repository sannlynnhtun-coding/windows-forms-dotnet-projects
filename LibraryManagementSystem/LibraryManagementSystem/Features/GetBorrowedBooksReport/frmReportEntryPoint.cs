using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmReport
{
    private void ShowBorrowedReport(string period)
    {
        #region Show Borrowed Report

        var result = borrowed.Execute(new(period, dtp_strtDate.Value.Date, dtp_endDate.Value.Date));

        if (result.IsSuccess)
            Render(result.Data.Table, result.Data.TemplateName);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
