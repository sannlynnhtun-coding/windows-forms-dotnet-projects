using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem;

public partial class frmLevel : Form
{
    private readonly IServiceProvider services;

    public frmLevel() : this(AppServices.Provider)
    {
    }

    public frmLevel(IServiceProvider services)
    {
        #region Initialize frm Level

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private string id = "";

    private void frmLevel_Load(object sender, EventArgs e)
    {
        #region frm Level Load

        id = "";

        txtLevel.Clear();

        txtSearch_TextChanged(sender, e);

        #endregion
    }

    private void dtgList_Click(object sender, EventArgs e)
    {
        #region dtg List Click

        if (dtgList.CurrentRow is null)
            return;

        id = Convert.ToString(dtgList.CurrentRow.Cells[0].Value);

        txtLevel.Text = Convert.ToString(dtgList.CurrentRow.Cells[1].Value);

        #endregion
    }

    private void btnsave_Click(object sender, EventArgs e)
    {
        #region btnsave Click

        if (id == "")
            Create();
        else
            UpdateRecord();

        #endregion
    }
}
