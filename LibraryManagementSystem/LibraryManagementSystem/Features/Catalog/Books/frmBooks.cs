using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using LibraryManagementSystem.Features.Catalog.Books;
using LibraryManagementSystem.Shared.LibraryLookups;
using LibraryManagementSystem.Features.Catalog.Categories;

namespace LibraryManagementSystem;

public partial class frmBooks : Form
{
    private readonly BooksGetBooksService getBooks;

    private readonly LibraryLookupsGetBookDetailsService getBook;

    private readonly LibraryLookupsGetCategoriesService getCategories;

    private readonly BooksCreateBookService createBook;

    private readonly BooksUpdateBookService updateBook;

    private readonly BooksDeleteBookService deleteBook;

    private bool binding = true;

    public frmBooks() : this(AppServices.Provider)
    {
    }

    public frmBooks(IServiceProvider services)
    {
        #region Initialize frm Books

        getBooks = services.GetRequiredService<BooksGetBooksService>();

        getBook = services.GetRequiredService<LibraryLookupsGetBookDetailsService>();

        getCategories = services.GetRequiredService<LibraryLookupsGetCategoriesService>();

        createBook = services.GetRequiredService<BooksCreateBookService>();

        updateBook = services.GetRequiredService<BooksUpdateBookService>();

        deleteBook = services.GetRequiredService<BooksDeleteBookService>();

        InitializeComponent();

        binding = false;

        #endregion
    }

    private void frmBooks_Load(object sender, EventArgs e) => btnNew_Click(sender, e);

    private void btnNew_Click(object sender, EventArgs e)
    {
        #region btn New Click

        binding = true;

        try
        {
            this.ClearInputFields();

            cboType.Text = "Unknown";

            dtpDatePublish.Value = DateTime.Today;
        }
        finally
        {
            binding = false;
        }

        btnUpdate.Enabled = false;

        btnSave.Enabled = true;

        btnDelete.Enabled = false;

        var categories = getCategories.GetCategories(new());

        if (categories.IsSuccess)
        {
            cboCategory.DisplayMember = "Category";
            cboCategory.ValueMember = "CategoryId";
            cboCategory.DataSource = categories.Data.Table;
        }
        else
            MessageBox.Show(categories.Message);

        RefreshBooks();

        #endregion
    }

    private void RefreshBooks()
    {
        #region Prepare result

        var result = getBooks.GetBooks(new(txtSearch.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            dtgList.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void dtgList_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtg List Cell Click

        if (dtgList.CurrentRow != null && !dtgList.CurrentRow.IsNewRow)
            txtAccessionNo.Text = Convert.ToString(dtgList.CurrentRow.Cells[0].Value);

        #endregion
    }

    private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        #region txt Search Text Changed

        if (!binding)
            RefreshBooks();

        #endregion
    }
}
