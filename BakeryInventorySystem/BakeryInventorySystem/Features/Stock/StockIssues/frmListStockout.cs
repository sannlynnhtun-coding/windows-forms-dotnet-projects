using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem;

public partial class frmListStockout : Form
{
    private readonly IServiceProvider services;

    public frmListStockout() : this(AppServices.Provider)
    {
    }

    public frmListStockout(IServiceProvider services)
    {
        #region Initialize frm List Stockout

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmListStockout_Load(object sender, EventArgs e) => btnRefresh_Click(sender, e);

    private void btnNew_Click(object sender, EventArgs e) => Close();

    private void Button1_Click(object sender, EventArgs e) => Close();

    private void TXTSEARCH_TextChanged(object sender, EventArgs e) => btnRefresh_Click(sender, e);
}
