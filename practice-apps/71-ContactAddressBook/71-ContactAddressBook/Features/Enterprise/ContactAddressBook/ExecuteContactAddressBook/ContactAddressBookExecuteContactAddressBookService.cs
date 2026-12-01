namespace ContactAddressBook.Features.Enterprise.ContactAddressBook;

public sealed class ContactAddressBookExecuteContactAddressBookService
{
    private readonly ContactAddressBookTask _task;

    public ContactAddressBookExecuteContactAddressBookService(ContactAddressBookTask task)
    {
        _task = task;
    }

    public Result<ExecuteContactAddressBookResponse> ExecuteContactAddressBook(ExecuteContactAddressBookRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
