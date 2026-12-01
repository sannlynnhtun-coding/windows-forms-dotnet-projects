namespace MP3MediaPlayer.Features.Utilities.MP3MediaPlayer;

public sealed class MP3MediaPlayerExecuteMP3MediaPlayerService
{
    private readonly MP3MediaPlayerTask _task;

    public MP3MediaPlayerExecuteMP3MediaPlayerService(MP3MediaPlayerTask task)
    {
        _task = task;
    }

    public Result<ExecuteMP3MediaPlayerResponse> ExecuteMP3MediaPlayer(ExecuteMP3MediaPlayerRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
