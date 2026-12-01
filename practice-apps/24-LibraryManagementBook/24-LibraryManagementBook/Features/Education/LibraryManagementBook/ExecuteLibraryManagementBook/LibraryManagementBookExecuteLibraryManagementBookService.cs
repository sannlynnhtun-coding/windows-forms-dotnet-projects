namespace LibraryManagementBook.Features.Education.LibraryManagementBook;

public sealed class LibraryManagementBookExecuteLibraryManagementBookService
{
    private readonly LibraryManagementBookTask _task;

    public LibraryManagementBookExecuteLibraryManagementBookService(LibraryManagementBookTask task)
    {
        _task = task;
    }

    public Result<ExecuteLibraryManagementBookResponse> ExecuteLibraryManagementBook(ExecuteLibraryManagementBookRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
