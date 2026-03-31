namespace TruckSystem.Application.DTO.Interchanges;

public record InterchangeDto(
    int InterchangeId,
    string InterchangeNo,
    int TruckEntryId,
    string TruckNo,
    DateTime FinalDate,
    string? BLNo,
    string? DONo,
    string DriverNo,
    string Destination,
    string? GoodDescription,
    string TruckBackNo,
    string Agency,
    string AgentName,
    string AgentPhoneNo,
    string? SealNumber,
    string? ShippingLineReferenceNo,
    DateTime? DateAdded,
    string? AddedBy);

public record CreateInterchangeRequest(
    int TruckEntryId,
    DateTime FinalDate,
    string? BLNo,
    string? DONo,
    string DriverNo,
    string Destination,
    string? GoodDescription,
    string TruckBackNo,
    string Agency,
    string AgentName,
    string AgentPhoneNo,
    string AgentId,
    string? SealNumber,
    string? ShippingLineReferenceNo);

public record TransferNoteDto(
    int TransferNoteId,
    string TransferNoteNo,
    int TruckEntryId,
    string TruckNo,
    DateTime FinalDate,
    string? BLNo,
    string? DONo,
    string DriverNo,
    string Destination,
    string TruckBackNo,
    string Agency,
    string AgentName,
    bool ArrivalStatus);

public record CreateTransferNoteRequest(
    int TruckEntryId,
    DateTime FinalDate,
    string? BLNo,
    string? DONo,
    string DriverNo,
    string Destination,
    string? GoodDescription,
    string TruckBackNo,
    string Agency,
    string AgentName,
    string AgentPhoneNo,
    string AgentId,
    string? SealNumber,
    string? ShippingLineReferenceNo);

public record InterchangeListRequest(
    string? TruckNo,
    string? InterchangeNo,
    string? Destination,
    int? UnitId,
    DateTime? DateFrom,
    DateTime? DateTo,
    int PageNumber = 1,
    int PageSize = 20);
