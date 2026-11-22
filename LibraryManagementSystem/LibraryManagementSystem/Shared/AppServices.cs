using LibraryManagementSystem.Features.ShowLibraryReports;
using LibraryManagementSystem.Features.ShowLibraryDashboard;
using LibraryManagementSystem.Features.CalculateOverdueFee;
using LibraryManagementSystem.Features.SettleOverdueLoan;
using LibraryManagementSystem.Features.ReturnBook;
using LibraryManagementSystem.Features.BorrowBook;
using LibraryManagementSystem.Features.DeactivateBorrower;
using LibraryManagementSystem.Features.UpdateBorrower;
using LibraryManagementSystem.Features.CreateBorrower;
using LibraryManagementSystem.Features.DeleteLibraryUser;
using LibraryManagementSystem.Features.UpdateLibraryUser;
using LibraryManagementSystem.Features.CreateLibraryUser;
using LibraryManagementSystem.Features.DeleteCategory;
using LibraryManagementSystem.Features.UpdateCategory;
using LibraryManagementSystem.Features.CreateCategory;
using LibraryManagementSystem.Features.DeleteBook;
using LibraryManagementSystem.Features.UpdateBook;
using LibraryManagementSystem.Features.CreateBook;
using LibraryManagementSystem.Features.GetLoanOverdueDuration;
using LibraryManagementSystem.Features.GetBorrowingOptions;
using LibraryManagementSystem.Features.GetOverdueBooksReport;
using LibraryManagementSystem.Features.GetReturnedBooksReport;
using LibraryManagementSystem.Features.GetBorrowedBooksReport;
using LibraryManagementSystem.Features.GetBookCopyCountReport;
using LibraryManagementSystem.Features.GetBookCatalogReport;
using LibraryManagementSystem.Features.GetActivityLogsReport;
using LibraryManagementSystem.Features.GetLibraryUsers;
using LibraryManagementSystem.Features.GetOverdueLoans;
using LibraryManagementSystem.Features.GetLoanDetails;
using LibraryManagementSystem.Features.GetReturnedBooks;
using LibraryManagementSystem.Features.GetReturnableLoans;
using LibraryManagementSystem.Features.GetBookLoans;
using LibraryManagementSystem.Features.GetBorrowerDetails;
using LibraryManagementSystem.Features.GetBorrowers;
using LibraryManagementSystem.Features.GetCategories;
using LibraryManagementSystem.Features.GetBookDetails;
using LibraryManagementSystem.Features.GetBooks;
using LibraryManagementSystem.Features.AuthenticateUser;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare operation data

        var services = new ServiceCollection();

        #endregion

        #region Apply operation changes

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddSingleton(
            new LibraryManagementSystem.Shared.BorrowerPhotos(
            System.IO.Path.Combine(
            AppContext.BaseDirectory,
            "BorrowerPhoto")));

        services.AddSingleton<LibraryManagementSystem.Shared.IDatabaseConnections, LibraryManagementSystem.Shared.DatabaseConnections>();

        services.AddGetBooksFeature();

        services.AddGetBookDetailsFeature();

        services.AddGetCategoriesFeature();

        services.AddGetBorrowersFeature();

        services.AddGetBorrowerDetailsFeature();

        services.AddGetBookLoansFeature();

        services.AddGetReturnableLoansFeature();

        services.AddGetReturnedBooksFeature();

        services.AddGetLoanDetailsFeature();

        services.AddGetOverdueLoansFeature();

        services.AddGetLibraryUsersFeature();

        services.AddGetActivityLogsReportFeature();

        services.AddGetBookCatalogReportFeature();

        services.AddGetBookCopyCountReportFeature();

        services.AddGetBorrowedBooksReportFeature();

        services.AddGetReturnedBooksReportFeature();

        services.AddGetOverdueBooksReportFeature();

        services.AddGetBorrowingOptionsFeature();

        services.AddGetLoanOverdueDurationFeature();

        services.AddCreateBookFeature();

        services.AddUpdateBookFeature();

        services.AddDeleteBookFeature();

        services.AddCreateCategoryFeature();

        services.AddUpdateCategoryFeature();

        services.AddDeleteCategoryFeature();

        services.AddCreateLibraryUserFeature();

        services.AddUpdateLibraryUserFeature();

        services.AddDeleteLibraryUserFeature();

        services.AddCreateBorrowerFeature();

        services.AddUpdateBorrowerFeature();

        services.AddDeactivateBorrowerFeature();

        services.AddBorrowBookFeature();

        services.AddReturnBookFeature();

        services.AddSettleOverdueLoanFeature();

        services.AddCalculateOverdueFeeFeature();

        services.AddShowLibraryDashboardFeature();

        services.AddShowLibraryReportsFeature();

        services.AddAuthenticateUserFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
