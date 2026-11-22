using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem;

public partial class LEDGERAM : Form
{
    private readonly IServiceProvider services;

    public LEDGERAM() : this(AppServices.Provider)
    {
    }

    public LEDGERAM(IServiceProvider services)
    {
        #region Initialize LEDGERAM

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void btn_close_Click(object sender, EventArgs e)
    {
        #region btn close Click

        Close();

        #endregion
    }
}
