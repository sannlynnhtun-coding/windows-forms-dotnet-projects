using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem;

public partial class frmApplyLeave : Form
{
    private readonly IServiceProvider services;

    public frmApplyLeave() : this(AppServices.Provider)
    {
    }

    public frmApplyLeave(IServiceProvider services)
    {
        #region Initialize frm Apply Leave

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void btnHistory_Click(object sender, EventArgs e)
    {
        #region btn History Click

        using var form = services.GetRequiredService<frmHistory>();

        form.ShowDialog(this);

        #endregion
    }
}
