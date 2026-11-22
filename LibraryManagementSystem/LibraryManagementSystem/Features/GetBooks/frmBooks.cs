using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using LibraryManagementSystem.Features.GetBooks;
using LibraryManagementSystem.Features.GetBookDetails;
using LibraryManagementSystem.Features.GetCategories;
using LibraryManagementSystem.Features.CreateBook;
using LibraryManagementSystem.Features.UpdateBook;
using LibraryManagementSystem.Features.DeleteBook;

namespace LibraryManagementSystem;

public partial class frmBooks : Form
{
    private readonly GetBooksService getBooks;

    private readonly GetBookDetailsService getBook;

    private readonly GetCategoriesService getCategories;

    private readonly CreateBookService createBook;

    private readonly UpdateBookService updateBook;

    private readonly DeleteBookService deleteBook;

    private bool binding = true;

    public frmBooks() : this(AppServices.Provider)
    {
    }

    public frmBooks(IServiceProvider services)
    {
        #region Initialize frm Books

        getBooks = services.GetRequiredService<GetBooksService>();

        getBook = services.GetRequiredService<GetBookDetailsService>();

        getCategories = services.GetRequiredService<GetCategoriesService>();

        createBook = services.GetRequiredService<CreateBookService>();

        updateBook = services.GetRequiredService<UpdateBookService>();

        deleteBook = services.GetRequiredService<DeleteBookService>();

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
            FormUi.Clear(this);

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

        var categories = getCategories.Execute(new());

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

        var result = getBooks.Execute(new(txtSearch.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            FormUi.Bind(dtgList, result.Data.Table);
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
