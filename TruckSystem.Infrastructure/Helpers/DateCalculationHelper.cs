using TruckSystem.Application.Context;

namespace TruckSystem.Infrastructure.Helpers;

/// <summary>
/// Calculates payable nights excluding Sundays and public holidays,
/// preserving the exact business rule from the legacy MVC system.
/// </summary>
public class DateCalculationHelper
{
    private readonly IApplicationDbContext _context;

    public DateCalculationHelper(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Calculates the number of payable nights between two dates.
    /// Excludes Sundays and public holidays (matches legacy GetNumberOfNights logic).
    /// </summary>
    public async Task<int> GetPayableNightsAsync(DateTime startDate, DateTime endDate, CancellationToken ct = default)
    {
        if (endDate <= startDate) return 0;

        var holidayDates = await GetHolidayDatesAsync(startDate, endDate, ct);
        int payableNights = 0;

        var current = startDate.Date;
        while (current < endDate.Date)
        {
            if (current.DayOfWeek != DayOfWeek.Sunday && !holidayDates.Contains(current))
                payableNights++;
            current = current.AddDays(1);
        }

        return payableNights;
    }

    /// <summary>
    /// Calculates total nights including Sundays but still excluding public holidays.
    /// Used in some reporting contexts.
    /// </summary>
    public async Task<int> GetTotalNightsExcludingHolidaysAsync(DateTime startDate, DateTime endDate, CancellationToken ct = default)
    {
        if (endDate <= startDate) return 0;

        var holidayDates = await GetHolidayDatesAsync(startDate, endDate, ct);
        int nights = 0;

        var current = startDate.Date;
        while (current < endDate.Date)
        {
            if (!holidayDates.Contains(current))
                nights++;
            current = current.AddDays(1);
        }

        return nights;
    }

    private async Task<HashSet<DateTime>> GetHolidayDatesAsync(DateTime startDate, DateTime endDate, CancellationToken ct)
    {
        var holidays = _context.PublicHolidays
            .Where(h => !h.IsDeleted && h.HolidayDate.Date >= startDate.Date && h.HolidayDate.Date <= endDate.Date)
            .Select(h => h.HolidayDate.Date)
            .ToHashSet();

        return holidays;
    }
}
