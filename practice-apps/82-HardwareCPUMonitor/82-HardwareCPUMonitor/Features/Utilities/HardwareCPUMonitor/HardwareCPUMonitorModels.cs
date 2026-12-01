namespace HardwareCPUMonitor.Features.Utilities.HardwareCPUMonitor;

public sealed record HardwareCPUMonitorRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowHardwareCPUMonitorRequest;

public sealed record ShowHardwareCPUMonitorResponse(
    IReadOnlyList<HardwareCPUMonitorRecordDto> Records);

public sealed record ExecuteHardwareCPUMonitorRequest(
    string RecordId,
    int Units);

public sealed record ExecuteHardwareCPUMonitorResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
