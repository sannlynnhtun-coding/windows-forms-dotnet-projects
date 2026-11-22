using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem;

public partial class frmEditProduct : Form
{
    private readonly IServiceProvider services;

    public frmEditProduct() : this(AppServices.Provider)
    {
    }

    public frmEditProduct(IServiceProvider services)
    {
        #region Initialize frm Edit Product

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private string code = "";

    private frmListofProducts parent;

    public frmEditProduct(string code, frmListofProducts parent) : this(AppServices.Provider)
    {
        #region Initialize frm Edit Product

        this.code = code;
        this.parent = parent;

        #endregion
    }

    public frmEditProduct(string code, frmListofProducts parent, IServiceProvider services) : this(services)
    {
        #region Initialize frm Edit Product

        this.code = code;
        this.parent = parent;

        #endregion
    }

    private void btnList_Click(object sender, EventArgs e)
    {
        #region btn List Click

        parent?.refresh();

        Close();

        #endregion
    }
}
