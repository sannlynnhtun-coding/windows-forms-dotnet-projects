using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;

namespace InventorySystem;

public partial class frmUsers : Form
{
    private readonly IServiceProvider services;

    public frmUsers() : this(AppServices.Provider)
    {
    }

    public frmUsers(IServiceProvider services)
    {
        #region Initialize frm Users

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmUsers_Load(object sender, EventArgs e) => btn_New_Click(sender, e);

    private void Button1_Click(object sender, EventArgs e) => Close();

    private void dtg_listUser_Click(object sender, EventArgs e)
    {
        #region dtg list User Click

        var r = dtg_listUser.CurrentRow;

        if (r is null)
            return;

        lbl_id.Text = Convert.ToString(r.Cells[0].Value);

        txt_name.Text = Convert.ToString(r.Cells[1].Value);

        txt_username.Text = Convert.ToString(r.Cells[2].Value);

        cbo_type.Text = Convert.ToString(r.Cells[3].Value);

        txt_pass.Clear();

        #endregion
    }

    private void lbl_id_TextChanged(object sender, EventArgs e)
    {
        #region lbl id Text Changed

        bool editing = lbl_id.Text != "id";

        btn_update.Enabled = editing;

        btn_delete.Enabled = editing;

        btn_saveuser.Enabled = !editing;

        #endregion
    }
}
