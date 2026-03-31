namespace TruckSystem.Application.DTO.Trucks;

public record TruckRegisterDto(
    int TruckRegisterId,
    string TruckNo,
    int CountryId,
    string CountryName,
    string? AxleType,
    bool IsAvailable,
    string? Colour,
    DateTime DateCreated);

public record CreateTruckRegisterRequest(
    string TruckNo,
    int CountryId,
    string? AxleType,
    string? Colour);

public record UpdateTruckRegisterRequest(
    int TruckRegisterId,
    string TruckNo,
    int CountryId,
    string? AxleType,
    bool IsAvailable,
    string? Colour);

public record TruckRegisterListRequest(
    string? SearchTerm,
    int? CountryId,
    bool? IsAvailable,
    int PageNumber = 1,
    int PageSize = 20);
