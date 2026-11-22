using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem;

public partial class frmUser : Form
{
    private readonly IServiceProvider services;

    public frmUser() : this(AppServices.Provider)
    {
    }

    public frmUser(IServiceProvider services)
    {
        #region Initialize frm User

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void ShowEditor(bool editing)
    {
        #region Apply operation changes

        Panel2.Visible = editing;

        Panel1.Visible = !editing;

        (editing ? Panel2 : Panel1).Dock = DockStyle.Fill;

        (editing ? Panel2 : Panel1).BringToFront();

        #endregion
    }

    private void tstripList_Click(object sender, EventArgs e)
    {
        #region tstrip List Click

        ShowEditor(false);

        txtsearch_TextChanged(sender, e);

        #endregion
    }

    private void frmUser_Load(object sender, EventArgs e) => tstripList_Click(sender, e);

    private void btnsave_Click(object sender, EventArgs e)
    {
        #region btnsave Click

        if (lblTitle.Text == "Update User")
            UpdateUser();
        else
            CreateUser();

        #endregion
    }

    private void Button1_Click(object sender, EventArgs e) => Close();

    private void Button2_Click(object sender, EventArgs e) => Close();
}
