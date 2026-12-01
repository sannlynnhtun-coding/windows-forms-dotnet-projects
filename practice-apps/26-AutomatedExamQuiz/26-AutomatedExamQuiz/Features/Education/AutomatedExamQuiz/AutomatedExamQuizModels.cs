namespace AutomatedExamQuiz.Features.Education.AutomatedExamQuiz;

public sealed record AutomatedExamQuizRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowAutomatedExamQuizRequest;

public sealed record ShowAutomatedExamQuizResponse(
    IReadOnlyList<AutomatedExamQuizRecordDto> Records);

public sealed record ExecuteAutomatedExamQuizRequest(
    string RecordId,
    int Units);

public sealed record ExecuteAutomatedExamQuizResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
