namespace TruckSystem.Application.DTO.Payments;

public record PaymentDto(
    int PaymentId,
    int TruckEntryId,
    string TruckNo,
    decimal PaymentAmount,
    int PaidDays,
    int ChargeId,
    decimal ChargeAmount,
    bool Status,
    DateTime DateCreated);

public record CreatePaymentRequest(
    int TruckEntryId,
    decimal PaymentAmount,
    int PaidDays,
    int ChargeId);

public record WaitingAreaDto(
    int WaitingId,
    int TruckEntryId,
    string TruckNo,
    DateTime EntryDate,
    DateTime? ExitDate,
    int DaysSpent,
    int PayableDays,
    int DaysPaid,
    string? InvoiceNo);

public record DaysCalculationDto(
    int TruckEntryId,
    DateTime DateArrival,
    int TotalNights,
    int PayableNights,
    int WaivedDays,
    int PaidDays,
    int RemainingPayableNights,
    decimal ChargePerDay,
    decimal TotalOutstanding);
