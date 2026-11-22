using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem;

public partial class frmMaintenance : Form
{
    private readonly IServiceProvider services;

    private string positionID = "", departmentid = "";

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

    private void dtglistposition_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtglistposition Cell Click

        if (e.RowIndex < 0)
            return;

        positionID = Convert.ToString(dtglistposition.Rows[e.RowIndex].Cells[0].Value);

        txtposition.Text = Convert.ToString(dtglistposition.Rows[e.RowIndex].Cells[1].Value);

        #endregion
    }

    private void dtgdeptlist_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtgdeptlist Cell Click

        if (e.RowIndex < 0)
            return;

        departmentid = Convert.ToString(dtgdeptlist.Rows[e.RowIndex].Cells[0].Value);

        txtdepartment.Text = Convert.ToString(dtgdeptlist.Rows[e.RowIndex].Cells[1].Value);

        #endregion
    }
}
