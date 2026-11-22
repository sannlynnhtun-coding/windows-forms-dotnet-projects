using Shared;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem;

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

    private void frmUser_Load(object sender, EventArgs e) => btnnew_Click(sender, e);

    private void btnnew_Click(object sender, EventArgs e)
    {
        #region btnnew Click

        Panel2.ClearInputFields();

        cbotype.Text = "";

        LBLUSERID.Text = "USERID";

        RefreshUsers();

        #endregion
    }

    private void txtsearch_TextChanged(object sender, EventArgs e) => RefreshUsers();

    private void btnclose_Click(object sender, EventArgs e) => Close();

    private void btnsave_Click(object sender, EventArgs e)
    {
        #region btnsave Click

        if (LBLUSERID.Text == "USERID")
            CreateUser();
        else
            UpdateUser();

        #endregion
    }
}
