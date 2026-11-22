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
}
