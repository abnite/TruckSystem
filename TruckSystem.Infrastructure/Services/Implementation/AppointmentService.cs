using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Appointments;
using TruckSystem.Application.Identity;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.ViewModels;
using TruckSystem.Domain.Entities;
using TruckSystem.Domain.Enums;
using TruckSystem.Infrastructure.Helpers;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class AppointmentService : IAppointmentService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly InterchangeNumberGenerator _numberGenerator;

    public AppointmentService(IApplicationDbContext context, ICurrentUserService currentUser, InterchangeNumberGenerator numberGenerator)
    {
        _context = context;
        _currentUser = currentUser;
        _numberGenerator = numberGenerator;
    }

    public async Task<IEnumerable<SlotDto>> GetAvailableSlotsAsync(SlotAvailabilityRequest request, CancellationToken ct = default)
    {
        var slots = await _context.AppointmentSlots
            .Include(x => x.Appointments)
            .Where(x => x.SlotDate.Date == request.Date.Date
                && x.TerminalLocation == request.TerminalLocation
                && x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.StartTime)
            .ToListAsync(ct);

        return slots.Select(s =>
        {
            var booked = s.Appointments.Count(a => !a.IsDeleted && a.Status != AppointmentStatus.Cancelled);
            return new SlotDto(s.Id, s.SlotDate, s.StartTime, s.EndTime,
                s.MaxTrucks, booked, Math.Max(0, s.MaxTrucks - booked),
                s.TerminalLocation, s.IsActive);
        });
    }

    public async Task<PagedResult<AppointmentDto>> GetAppointmentsAsync(AppointmentListRequest request, CancellationToken ct = default)
    {
        var query = _context.TruckAppointments
            .Include(x => x.Slot)
            .Include(x => x.Containers)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.TruckLicense))
            query = query.Where(x => x.TruckLicense.Contains(request.TruckLicense));
        if (!string.IsNullOrWhiteSpace(request.AgencyName))
            query = query.Where(x => x.AgencyName.Contains(request.AgencyName));
        if (!string.IsNullOrWhiteSpace(request.TerminalLocation))
            query = query.Where(x => x.Slot != null && x.Slot.TerminalLocation == request.TerminalLocation);
        if (request.Status.HasValue) query = query.Where(x => x.Status == request.Status.Value);
        if (request.DateFrom.HasValue) query = query.Where(x => x.Slot != null && x.Slot.SlotDate >= request.DateFrom.Value);
        if (request.DateTo.HasValue) query = query.Where(x => x.Slot != null && x.Slot.SlotDate <= request.DateTo.Value);

        var total = await query.CountAsync(ct);
        var raw = await query.OrderByDescending(x => x.DateAdded)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(ct);

        var items = raw.Select(x => MapToDto(x)).ToList();
        return new PagedResult<AppointmentDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<AppointmentDto?> GetAppointmentByIdAsync(Guid id, CancellationToken ct = default)
    {
        var a = await _context.TruckAppointments
            .Include(x => x.Slot).Include(x => x.Containers)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        return a == null ? null : MapToDto(a);
    }

    public async Task<AppointmentDto?> GetAppointmentByReferenceAsync(string referenceNumber, CancellationToken ct = default)
    {
        var a = await _context.TruckAppointments
            .Include(x => x.Slot).Include(x => x.Containers)
            .FirstOrDefaultAsync(x => x.ReferenceNumber == referenceNumber, ct);
        return a == null ? null : MapToDto(a);
    }

    public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentRequest request, CancellationToken ct = default)
    {
        var slot = await _context.AppointmentSlots.Include(x => x.Appointments)
            .FirstOrDefaultAsync(x => x.Id == request.AppointmentSlotId && x.IsActive && !x.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Appointment slot {request.AppointmentSlotId} not found.");

        var booked = slot.Appointments.Count(a => !a.IsDeleted && a.Status != AppointmentStatus.Cancelled);
        if (booked >= slot.MaxTrucks)
            throw new InvalidOperationException("This appointment slot is fully booked.");

        var appointment = new TruckAppointment
        {
            ConbisInvoiceId = request.ConbisInvoiceId,
            AppointmentSlotId = request.AppointmentSlotId,
            TruckLicense = request.TruckLicense.ToUpper().Trim(),
            DriverName = request.DriverName.Trim(),
            AgencyName = request.AgencyName.Trim(),
            AgencyEmail = request.AgencyEmail.Trim(),
            DriverContact = request.DriverContact.Trim(),
            Status = AppointmentStatus.Scheduled,
            ReferenceNumber = _numberGenerator.GenerateAppointmentReference()
        };

        _context.TruckAppointments.Add(appointment);
        await _context.SaveChangesAsync(ct);

        foreach (var c in request.Containers)
        {
            _context.AppointmentContainers.Add(new AppointmentContainer
            {
                TruckAppointmentId = appointment.Id,
                ContainerNumber = c.ContainerNumber.ToUpper().Trim(),
                ContainerSize = c.ContainerSize,
                ContainerType = c.ContainerType
            });
        }
        await _context.SaveChangesAsync(ct);

        return (await GetAppointmentByIdAsync(appointment.Id, ct))!;
    }

    public async Task<AppointmentDto> UpdateAppointmentStatusAsync(UpdateAppointmentStatusRequest request, CancellationToken ct = default)
    {
        var appointment = await _context.TruckAppointments.FindAsync(new object[] { request.AppointmentId }, ct)
            ?? throw new KeyNotFoundException($"Appointment {request.AppointmentId} not found.");

        appointment.Status = request.Status;
        appointment.UpdatedAt = DateTime.UtcNow;

        if (request.Status == AppointmentStatus.CheckedIn) appointment.CheckInTime = DateTime.UtcNow;
        if (request.Status == AppointmentStatus.Completed) appointment.CompletionTime = DateTime.UtcNow;
        if (request.Status == AppointmentStatus.Cancelled) appointment.CancellationReason = request.CancellationReason;

        await _context.SaveChangesAsync(ct);
        return (await GetAppointmentByIdAsync(appointment.Id, ct))!;
    }

    public async Task CancelAppointmentAsync(Guid id, string cancellationReason, CancellationToken ct = default)
    {
        var appointment = await _context.TruckAppointments.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"Appointment {id} not found.");
        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancellationReason = cancellationReason;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
    }

    public async Task<SlotConfigurationDto?> GetSlotConfigurationAsync(CancellationToken ct = default)
    {
        var config = await _context.SlotConfigurations.FirstOrDefaultAsync(x => !x.IsDeleted, ct);
        if (config == null) return null;
        return new SlotConfigurationDto(config.Id, config.DayStartTime, config.DayEndTime,
            config.SlotDurationMinutes, config.MaxTrucksPerSlot, config.DaysInAdvance,
            config.AutoGenerateEnabled, config.TerminalLocations);
    }

    public async Task<SlotConfigurationDto> UpdateSlotConfigurationAsync(UpdateSlotConfigurationRequest request, CancellationToken ct = default)
    {
        var config = await _context.SlotConfigurations.FindAsync(new object[] { request.Id }, ct)
            ?? throw new KeyNotFoundException($"SlotConfiguration {request.Id} not found.");
        config.DayStartTime = request.DayStartTime;
        config.DayEndTime = request.DayEndTime;
        config.SlotDurationMinutes = request.SlotDurationMinutes;
        config.MaxTrucksPerSlot = request.MaxTrucksPerSlot;
        config.DaysInAdvance = request.DaysInAdvance;
        config.AutoGenerateEnabled = request.AutoGenerateEnabled;
        config.TerminalLocations = request.TerminalLocations;
        await _context.SaveChangesAsync(ct);
        return new SlotConfigurationDto(config.Id, config.DayStartTime, config.DayEndTime,
            config.SlotDurationMinutes, config.MaxTrucksPerSlot, config.DaysInAdvance,
            config.AutoGenerateEnabled, config.TerminalLocations);
    }

    public async Task EnsureFutureSlotsExistAsync(CancellationToken ct = default)
    {
        var config = await _context.SlotConfigurations.FirstOrDefaultAsync(x => x.AutoGenerateEnabled && !x.IsDeleted, ct);
        if (config == null) return;

        var terminals = config.TerminalLocations.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var today = DateTime.UtcNow.Date;
        var endDate = today.AddDays(config.DaysInAdvance);

        for (var date = today; date <= endDate; date = date.AddDays(1))
        {
            foreach (var terminal in terminals)
            {
                var slotExists = await _context.AppointmentSlots
                    .AnyAsync(s => s.SlotDate.Date == date && s.TerminalLocation == terminal && !s.IsDeleted, ct);
                if (slotExists) continue;

                var current = config.DayStartTime;
                while (current < config.DayEndTime)
                {
                    var end = current.Add(TimeSpan.FromMinutes(config.SlotDurationMinutes));
                    _context.AppointmentSlots.Add(new AppointmentSlot
                    {
                        SlotDate = date, StartTime = current, EndTime = end,
                        MaxTrucks = config.MaxTrucksPerSlot, TerminalLocation = terminal, IsActive = true
                    });
                    current = end;
                }
            }
        }
        await _context.SaveChangesAsync(ct);
    }

    private static AppointmentDto MapToDto(TruckAppointment a) =>
        new(a.Id, a.ConbisInvoiceId, a.AppointmentSlotId,
            a.Slot?.SlotDate ?? DateTime.MinValue,
            a.Slot?.StartTime ?? TimeSpan.Zero,
            a.TruckLicense, a.DriverName, a.AgencyName, a.AgencyEmail, a.DriverContact,
            a.Status, a.CheckInTime, a.CompletionTime, a.ReferenceNumber,
            a.Containers.Where(c => !c.IsDeleted)
                .Select(c => new AppointmentContainerDto(c.Id, c.ContainerNumber, c.ContainerSize, c.ContainerType)));
}
