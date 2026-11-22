using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem;

public partial class frmListofEmployee : Form
{
    private readonly IServiceProvider services;

    public frmListofEmployee() : this(AppServices.Provider)
    {
    }

    public frmListofEmployee(IServiceProvider services)
    {
        #region Initialize frm Listof Employee

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private string SelectedId => Convert.ToString(dtgemplist.CurrentRow?.Cells[0].Value) ?? "";

    private void txtempsearch_TextChanged(object sender, EventArgs e) => frmListofEmployee_Load(sender, e);

    private void btnEdit_Click(object sender, EventArgs e)
    {
        #region btn Edit Click

        if (SelectedId == "")
            return;

        using var form = services.GetRequiredService<Func<string, string, frmEmployee>>()(SelectedId, "Edit Employee");

        form.ShowDialog(this);

        frmListofEmployee_Load(sender, e);

        #endregion
    }
}
