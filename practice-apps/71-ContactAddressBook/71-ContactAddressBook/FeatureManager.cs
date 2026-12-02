using ContactAddressBook.Features.Enterprise.ContactAddressBook;
using ContactAddressBook.Shared.Database;

namespace ContactAddressBook;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<ContactAddressBookDatabase>();

        #endregion

        #region ContactAddressBook workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<ContactAddressBookForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<ContactAddressBookShowContactAddressBookService>();
        services.AddTransient<ContactAddressBookTask>();
        services.AddTransient<ContactAddressBookExecuteContactAddressBookService>();

        #endregion

        return services;
    }
}
