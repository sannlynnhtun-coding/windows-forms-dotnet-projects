using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem;

public partial class Users : Form
{
    private readonly IServiceProvider services;

    public Users() : this(AppServices.Provider)
    {
    }

    public Users(IServiceProvider services)
    {
        #region Initialize Users

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void Users_Load(object sender, EventArgs e)
    {
        #region Apply operation changes

        LoadChoices();

        RefreshList();

        #endregion
    }

    private void LoadChoices()
    {
    }

    private void btnclose_Click(object sender, EventArgs e)
    {
        #region btnclose Click

        Close();

        #endregion
    }

    private void btnclear_Click(object sender, EventArgs e)
    {
        #region btnclear Click

        this.ClearInputFields();

        #endregion
    }
}
