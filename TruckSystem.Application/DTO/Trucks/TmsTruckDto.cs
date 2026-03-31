using TruckSystem.Domain.Enums;

namespace TruckSystem.Application.DTO.Trucks;

public record TmsTruckRegisterDto(
    Guid Id,
    string TruckNo,
    int CountryId,
    string CountryName,
    string? AxleType,
    bool IsAvailable,
    string? Colour,
    string? CompanyName,
    string? TinNumber);

public record CreateTmsTruckRequest(
    string TruckNo,
    int CountryId,
    string? AxleType,
    string? Colour,
    string? CompanyName,
    string? TinNumber);

public record UpdateTmsTruckRequest(
    Guid Id,
    string TruckNo,
    int CountryId,
    string? AxleType,
    bool IsAvailable,
    string? Colour,
    string? CompanyName,
    string? TinNumber);

public record TmsDriverDto(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string LicenseNo,
    DateTime LicenseExpireDate,
    int CountryId,
    string CountryName,
    bool IsLicenseExpired);

public record CreateTmsDriverRequest(
    string FirstName,
    string LastName,
    string LicenseNo,
    DateTime LicenseExpireDate,
    int CountryId);

public record UpdateTmsDriverRequest(
    Guid Id,
    string FirstName,
    string LastName,
    string LicenseNo,
    DateTime LicenseExpireDate,
    int CountryId);

public record TmsTruckEntryDto(
    Guid Id,
    Guid TmsTruckRegisterId,
    string TruckNo,
    Guid? TmsDriverRegistrationId,
    string? DriverName,
    int UnitId,
    string UnitName,
    DateTime DateArrival,
    TruckStatus Status,
    string? InterchangeNo,
    DateTime DateCreated,
    string? CreatedBy);

public record CreateTmsTruckEntryRequest(
    Guid TmsTruckRegisterId,
    Guid? TmsDriverRegistrationId,
    int UnitId,
    DateTime DateArrival);

public record TmsTruckListRequest(
    string? SearchTerm,
    int? CountryId,
    bool? IsAvailable,
    int PageNumber = 1,
    int PageSize = 20);

public record TmsTruckEntryListRequest(
    string? TruckNo,
    int? UnitId,
    TruckStatus? Status,
    DateTime? DateFrom,
    DateTime? DateTo,
    int PageNumber = 1,
    int PageSize = 20);
