using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem;

public partial class frmReports : Form
{
    private readonly IServiceProvider services;

    public frmReports() : this(AppServices.Provider)
    {
    }

    public frmReports(IServiceProvider services)
    {
        #region Initialize frm Reports

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmReports_Load(object sender, EventArgs e) => txtsearch_TextChanged(sender, e);

    private void cboCategory_SelectedIndexChanged(object sender, EventArgs e) => txtsearch_TextChanged(sender, e);
}
