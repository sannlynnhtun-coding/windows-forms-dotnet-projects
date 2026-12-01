namespace CourierParcelDelivery.Features.Hospitality.CourierParcelDelivery;

public sealed record CourierParcelDeliveryRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowCourierParcelDeliveryRequest;

public sealed record ShowCourierParcelDeliveryResponse(
    IReadOnlyList<CourierParcelDeliveryRecordDto> Records);

public sealed record ExecuteCourierParcelDeliveryRequest(
    string RecordId,
    int Units);

public sealed record ExecuteCourierParcelDeliveryResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
