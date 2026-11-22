using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;

namespace InventorySystem;

public partial class frmSettings : Form
{
    private readonly IServiceProvider services;

    public frmSettings() : this(AppServices.Provider)
    {
    }

    public frmSettings(IServiceProvider services)
    {
        #region Initialize frm Settings

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private string typeid = "", unitid = "";

    private void dtgtypelist_Click(object sender, EventArgs e)
    {
        #region dtgtypelist Click

        var r = dtgtypelist.CurrentRow;

        if (r is null)
            return;

        typeid = Convert.ToString(r.Cells[0].Value);

        txtCategory.Text = Convert.ToString(r.Cells[1].Value);

        #endregion
    }

    private void dtgulist_Click(object sender, EventArgs e)
    {
        #region dtgulist Click

        var r = dtgulist.CurrentRow;

        if (r is null)
            return;

        unitid = Convert.ToString(r.Cells[0].Value);

        txtunit.Text = Convert.ToString(r.Cells[1].Value);

        #endregion
    }
}
