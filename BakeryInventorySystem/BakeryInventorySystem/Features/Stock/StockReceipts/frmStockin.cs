using Shared;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem;

public partial class frmStockin : Form
{
    private readonly IServiceProvider services;

    public frmStockin() : this(AppServices.Provider)
    {
    }

    public frmStockin(IServiceProvider services)
    {
        #region Initialize frm Stockin

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmStockin_Load(object sender, EventArgs e) => BTNNEW_Click(sender, e);

    private void BTNNEW_Click(object sender, EventArgs e)
    {
        #region Clear

        this.ClearInputFields();

        LBLMSG.Text = "";
        LBLMSG.BackColor = Color.Transparent;

        LoadNumber();

        LoadProductCodes();

        #endregion
    }

    private void BTNCLOSE_Click(object sender, EventArgs e) => Close();

    private void btnList_Click(object sender, EventArgs e)
    {
        #region btn List Click

        using var screen = services.GetRequiredService<frmListStockin>();

        screen.ShowDialog(this);

        #endregion
    }
}
