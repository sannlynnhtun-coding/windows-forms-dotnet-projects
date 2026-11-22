using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.GetLeaveHistory;

namespace LeaveManagementSystem;

public partial class frmHistory : Form
{
    private readonly GetLeaveHistoryService history;

    public frmHistory() : this(AppServices.Provider.GetRequiredService<GetLeaveHistoryService>())
    {
    }

    public frmHistory(GetLeaveHistoryService history)
    {
        #region Initialize frm History

        this.history = history;

        InitializeComponent();

        #endregion
    }

    private void frmHistory_Load(object sender, EventArgs e) => txtapprovesearch_TextChanged(sender, e);

    private void txtapprovesearch_TextChanged(object sender, EventArgs e)
    {
        #region txtapprovesearch Text Changed

        var result = history.Execute(new(txtapprovesearch.Text));

        if (result.IsSuccess)
            FormUi.Bind(dtgapprovedlist, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
