using LibraryManagementSystem.Shared.LibraryLookups;
using Shared;
using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using LibraryManagementSystem.Features.Catalog.Categories;

namespace LibraryManagementSystem;

public partial class frmCategories : Form
{
    private readonly LibraryLookupsGetCategoriesService getCategories;

    private readonly CategoriesCreateCategoryService createCategory;

    private readonly CategoriesUpdateCategoryService updateCategory;

    private readonly CategoriesDeleteCategoryService deleteCategory;

    private string categoryid = "0";

    public frmCategories() : this(AppServices.Provider)
    {
    }

    public frmCategories(IServiceProvider services)
    {
        #region Initialize frm Categories

        getCategories = services.GetRequiredService<LibraryLookupsGetCategoriesService>();

        createCategory = services.GetRequiredService<CategoriesCreateCategoryService>();

        updateCategory = services.GetRequiredService<CategoriesUpdateCategoryService>();

        deleteCategory = services.GetRequiredService<CategoriesDeleteCategoryService>();

        InitializeComponent();

        #endregion
    }

    private void frmCategories_Load(object sender, EventArgs e) => btnnew_Click(sender, e);

    private void btnnew_Click(object sender, EventArgs e)
    {
        #region btnnew Click

        categoryid = "0";

        txtCategory.Clear();

        txtDeweyDecimal.Clear();

        btndelete.Enabled = false;

        var result = getCategories.GetCategories(new());

        if (result.IsSuccess)
            dtglist.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }

    private void btnsave_Click(object sender, EventArgs e)
    {
        #region btnsave Click

        bool success = categoryid == "0" ? CreateCurrentCategory() : UpdateCurrentCategory();

        if (success)
            btnnew_Click(sender, e);

        #endregion
    }

    private void dtglist_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtglist Cell Click

        if (dtglist.CurrentRow == null || dtglist.CurrentRow.IsNewRow)
            return;

        categoryid = Convert.ToString(dtglist.CurrentRow.Cells[0].Value);

        txtCategory.Text = Convert.ToString(dtglist.CurrentRow.Cells[1].Value);

        txtDeweyDecimal.Text = Convert.ToString(dtglist.CurrentRow.Cells[2].Value);

        btndelete.Enabled = true;

        #endregion
    }
}
