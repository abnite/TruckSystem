namespace TruckSystem.Application.DTO.Settings;

public record PublicHolidayDto(int PublicHolidayId, DateTime HolidayDate, string? Description);

public record CreatePublicHolidayRequest(DateTime HolidayDate, string? Description);

public record UpdatePublicHolidayRequest(int PublicHolidayId, DateTime HolidayDate, string? Description);
