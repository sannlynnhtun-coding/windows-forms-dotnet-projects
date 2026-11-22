using SchoolLibrarySystem.Features.ShowLibraryReports;
using SchoolLibrarySystem.Features.ShowLibraryDashboard;
using SchoolLibrarySystem.Features.CalculateOverdueFee;
using SchoolLibrarySystem.Features.SettleOverdueLoan;
using SchoolLibrarySystem.Features.ReturnBook;
using SchoolLibrarySystem.Features.BorrowBook;
using SchoolLibrarySystem.Features.DeactivateBorrower;
using SchoolLibrarySystem.Features.UpdateBorrower;
using SchoolLibrarySystem.Features.CreateBorrower;
using SchoolLibrarySystem.Features.DeleteLibraryUser;
using SchoolLibrarySystem.Features.UpdateLibraryUser;
using SchoolLibrarySystem.Features.CreateLibraryUser;
using SchoolLibrarySystem.Features.DeleteCategory;
using SchoolLibrarySystem.Features.UpdateCategory;
using SchoolLibrarySystem.Features.CreateCategory;
using SchoolLibrarySystem.Features.DeleteBook;
using SchoolLibrarySystem.Features.UpdateBook;
using SchoolLibrarySystem.Features.CreateBook;
using SchoolLibrarySystem.Features.GetLoanOverdueDuration;
using SchoolLibrarySystem.Features.GetBorrowingOptions;
using SchoolLibrarySystem.Features.GetOverdueBooksReport;
using SchoolLibrarySystem.Features.GetReturnedBooksReport;
using SchoolLibrarySystem.Features.GetBorrowedBooksReport;
using SchoolLibrarySystem.Features.GetBookCopyCountReport;
using SchoolLibrarySystem.Features.GetBookCatalogReport;
using SchoolLibrarySystem.Features.GetActivityLogsReport;
using SchoolLibrarySystem.Features.GetLibraryUsers;
using SchoolLibrarySystem.Features.GetOverdueLoans;
using SchoolLibrarySystem.Features.GetLoanDetails;
using SchoolLibrarySystem.Features.GetReturnedBooks;
using SchoolLibrarySystem.Features.GetReturnableLoans;
using SchoolLibrarySystem.Features.GetBookLoans;
using SchoolLibrarySystem.Features.GetBorrowerDetails;
using SchoolLibrarySystem.Features.GetBorrowers;
using SchoolLibrarySystem.Features.GetCategories;
using SchoolLibrarySystem.Features.GetBookDetails;
using SchoolLibrarySystem.Features.GetBooks;
using SchoolLibrarySystem.Features.AuthenticateUser;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace SchoolLibrarySystem.Shared;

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
            new SchoolLibrarySystem.Shared.BorrowerPhotos(
            System.IO.Path.Combine(
            AppContext.BaseDirectory,
            "BorrowerPhoto")));

        services.AddSingleton<SchoolLibrarySystem.Shared.IDatabaseConnections, SchoolLibrarySystem.Shared.DatabaseConnections>();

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
