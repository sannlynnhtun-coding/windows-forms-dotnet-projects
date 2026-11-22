using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem;

public partial class frmMaintenance : Form
{
    private readonly IServiceProvider services;

    public frmMaintenance() : this(AppServices.Provider)
    {
    }

    public frmMaintenance(IServiceProvider services)
    {
        #region Initialize frm Maintenance

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmMaintenance_Load(object sender, EventArgs e)
    {
        #region frm Maintenance Load

        btnpositionload_Click(sender, e);

        btndeptLoad_Click(sender, e);

        #endregion
    }
}
