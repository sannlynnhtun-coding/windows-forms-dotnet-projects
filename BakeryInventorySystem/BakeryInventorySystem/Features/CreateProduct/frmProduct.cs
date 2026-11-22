using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem;

public partial class frmProduct : Form
{
    private readonly IServiceProvider services;

    public frmProduct() : this(AppServices.Provider)
    {
    }

    public frmProduct(IServiceProvider services)
    {
        #region Initialize frm Product

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmProduct_Load(object sender, EventArgs e) => Button1_Click(sender, e);

    private void Button2_Click(object sender, EventArgs e) => Close();
}
