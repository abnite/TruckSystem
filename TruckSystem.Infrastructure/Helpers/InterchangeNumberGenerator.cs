using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;

namespace TruckSystem.Infrastructure.Helpers;

/// <summary>
/// Generates interchange and transfer note numbers using the legacy format:
/// {UnitCode}-{TruckEntryId:D9}-{Month}-{Year}
/// Example: MPS-000123456-3-2025
/// </summary>
public class InterchangeNumberGenerator
{
    private readonly IApplicationDbContext _context;

    public InterchangeNumberGenerator(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateInterchangeNumberAsync(int truckEntryId, CancellationToken ct = default)
    {
        var entry = await _context.TruckEntries
            .Include(x => x.Unit)
            .FirstOrDefaultAsync(x => x.TruckEntryId == truckEntryId, ct);

        if (entry is null)
            throw new InvalidOperationException($"TruckEntry {truckEntryId} not found.");

        var unitCode = GetUnitCode(entry.Unit?.UnitName);
        var now = DateTime.UtcNow;
        return $"{unitCode}-{truckEntryId:D9}-{now.Month}-{now.Year}";
    }

    public async Task<string> GenerateTransferNoteNumberAsync(int truckEntryId, CancellationToken ct = default)
    {
        var entry = await _context.TruckEntries
            .Include(x => x.Unit)
            .FirstOrDefaultAsync(x => x.TruckEntryId == truckEntryId, ct);

        if (entry is null)
            throw new InvalidOperationException($"TruckEntry {truckEntryId} not found.");

        var unitCode = GetUnitCode(entry.Unit?.UnitName);
        var now = DateTime.UtcNow;
        return $"{unitCode}-TN-{truckEntryId:D9}-{now.Month}{now.Year}";
    }

    public string GenerateTmsInterchangeNumber(Guid tmsTruckEntryId)
    {
        var now = DateTime.UtcNow;
        var shortId = tmsTruckEntryId.ToString("N")[..9].ToUpper();
        return $"TMS-{shortId}-{now.Month}-{now.Year}";
    }

    public string GenerateAppointmentReference()
    {
        var now = DateTime.UtcNow;
        var random = new Random();
        return $"APT-{now:yyyyMMdd}-{random.Next(10000, 99999)}";
    }

    private static string GetUnitCode(string? unitName)
    {
        if (string.IsNullOrWhiteSpace(unitName)) return "TSY";
        var words = unitName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length >= 2) return string.Concat(words.Take(3).Select(w => w[0])).ToUpper();
        return unitName.Length >= 3 ? unitName[..3].ToUpper() : unitName.ToUpper();
    }
}
