using LibraryManagementSystem.Shared.ActivityLogReads;
using LibraryManagementSystem.Features.Reports.LibraryReports;
using LibraryManagementSystem.Features.Home.Dashboard;
using LibraryManagementSystem.Features.Circulation.OverdueSettlement;
using LibraryManagementSystem.Features.Circulation.Returns;
using LibraryManagementSystem.Features.Circulation.Borrowing;
using LibraryManagementSystem.Features.People.Borrowers;
using LibraryManagementSystem.Features.Administration.Users;
using LibraryManagementSystem.Features.Catalog.Categories;
using LibraryManagementSystem.Features.Catalog.Books;
using LibraryManagementSystem.Features.Reports.ActivityLogs;
using LibraryManagementSystem.Shared.LibraryLookups;
using LibraryManagementSystem.Features.Security.SignIn;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare services

        var services = new ServiceCollection();

        #endregion

        #region Add singleton

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddSingleton(
            new LibraryManagementSystem.Features.People.Borrowers.BorrowerPhotos(
            System.IO.Path.Combine(
            AppContext.BaseDirectory,
            "BorrowerPhoto")));

        services.AddSingleton<LibraryManagementSystem.Shared.IDatabaseConnections, LibraryManagementSystem.Shared.DatabaseConnections>();

        services.AddGetBooksFeature();

        services.AddGetBookDetailsFeature();

        services.AddCategoriesScreen();

        services.AddGetCategoriesFeature();

        services.AddGetBorrowersFeature();

        services.AddGetBorrowerDetailsFeature();

        services.AddGetBookLoansFeature();

        services.AddGetReturnableLoansFeature();

        services.AddGetReturnedBooksFeature();

        services.AddGetLoanDetailsFeature();

        services.AddGetOverdueLoansFeature();

        services.AddGetLibraryUsersFeature();

        services.AddActivityLogsScreen();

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
