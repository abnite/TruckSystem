namespace TruckSystem.Application.DTO.Settings;

public record CountryDto(int CountryId, string CountryName);

public record CreateCountryRequest(string CountryName);

public record UpdateCountryRequest(int CountryId, string CountryName);

// ─── Driver ───────────────────────────────────────────────────────────────────
namespace TruckSystem.Application.DTO.Settings
{
    public record DriverDto(
        int DriverId,
        string FirstName,
        string LastName,
        string FullName,
        string LicenseNo,
        DateTime LicenseExpireDate,
        int CountryId,
        string CountryName,
        bool IsLicenseExpired);

    public record CreateDriverRequest(
        string FirstName,
        string LastName,
        string LicenseNo,
        DateTime LicenseExpireDate,
        int CountryId);

    public record UpdateDriverRequest(
        int DriverId,
        string FirstName,
        string LastName,
        string LicenseNo,
        DateTime LicenseExpireDate,
        int CountryId);

    public record DriverListRequest(
        string? SearchTerm,
        int? CountryId,
        int PageNumber = 1,
        int PageSize = 20);
}
