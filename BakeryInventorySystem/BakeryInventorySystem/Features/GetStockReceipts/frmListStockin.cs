using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem;

public partial class frmListStockin : Form
{
    private readonly IServiceProvider services;

    public frmListStockin() : this(AppServices.Provider)
    {
    }

    public frmListStockin(IServiceProvider services)
    {
        #region Initialize frm List Stockin

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmListStockin_Load(object sender, EventArgs e) => btnRefresh_Click(sender, e);

    private void btnNew_Click(object sender, EventArgs e) => Close();

    private void Button1_Click(object sender, EventArgs e) => Close();

    private void TXTSEARCH_TextChanged(object sender, EventArgs e) => btnRefresh_Click(sender, e);
}
