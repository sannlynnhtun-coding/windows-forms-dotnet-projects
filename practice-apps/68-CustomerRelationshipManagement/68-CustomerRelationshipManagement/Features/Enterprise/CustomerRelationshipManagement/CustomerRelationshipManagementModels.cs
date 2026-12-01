namespace CustomerRelationshipManagement.Features.Enterprise.CustomerRelationshipManagement;

public sealed record CustomerRelationshipManagementRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowCustomerRelationshipManagementRequest;

public sealed record ShowCustomerRelationshipManagementResponse(
    IReadOnlyList<CustomerRelationshipManagementRecordDto> Records);

public sealed record ExecuteCustomerRelationshipManagementRequest(
    string RecordId,
    int Units);

public sealed record ExecuteCustomerRelationshipManagementResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
