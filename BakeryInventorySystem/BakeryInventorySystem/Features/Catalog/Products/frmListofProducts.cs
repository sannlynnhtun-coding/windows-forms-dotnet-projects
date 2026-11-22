using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem;

public partial class frmListofProducts : Form
{
    private readonly IServiceProvider services;

    public frmListofProducts() : this(AppServices.Provider)
    {
    }

    public frmListofProducts(IServiceProvider services)
    {
        #region Initialize frm Listof Products

        this.services = services;

        InitializeComponent();

        #endregion
    }

    public void refresh() => TXTSEARCH_TextChanged(this, EventArgs.Empty);

    private void btnNew_Click(object sender, EventArgs e)
    {
        #region btn New Click

        using var screen = services.GetRequiredService<frmProduct>();

        screen.ShowDialog(this);

        refresh();

        #endregion
    }

    private void btnRefresh_Click(object sender, EventArgs e) => refresh();

    private void Button1_Click(object sender, EventArgs e) => Close();

    private void frmListofProducts_Load(object sender, EventArgs e) => refresh();

    private void btnEdit_Click(object sender, EventArgs e)
    {
        #region btn Edit Click

        if (DTGLIST.CurrentRow is null)
            return;

        using var screen = services.GetRequiredService<Func<string, frmListofProducts, frmEditProduct>>()(
            Convert.ToString(DTGLIST.CurrentRow.Cells[0].Value),
            this);

        screen.ShowDialog(this);

        refresh();

        #endregion
    }
}
