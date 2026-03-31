using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TruckSystem.Data;
using TruckSystem.Interfaces;
using TruckSystem.Models.Appointments;

namespace TruckSystem.Services
{
    public class SlotGenerationService : ISlotGenerationService
    {
        private readonly TruckDbContext _context;
        private readonly IConfiguration _config;
        private readonly ILogger<SlotGenerationService> _logger;

        public SlotGenerationService(
            TruckDbContext context,
            IConfiguration config,
            ILogger<SlotGenerationService> logger)
        {
            _context = context;
            _config = config;
            _logger = logger;
        }

        public async Task EnsureFutureSlotsExistAsync()
        {
            try
            {
                var config = await _context.SlotConfigurations.FirstOrDefaultAsync();
                if (config == null || !config.AutoGenerateEnabled)
                {
                    _logger.LogInformation("Slot auto-generation is disabled");
                    return;
                }

                var endDate = DateTime.Today.AddDays(config.DaysInAdvance);
                await GenerateSlotsForPeriodAsync(DateTime.Today, endDate);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ensuring future slots exist");
            }
        }

        public async Task GenerateSlotsForPeriodAsync(DateTime startDate, DateTime endDate)
        {
            var config = await _context.SlotConfigurations.FirstOrDefaultAsync();
            if (config == null)
            {
                _logger.LogError("Slot configuration not found");
                return;
            }

            var terminals = config.TerminalLocations.Split(',');
            var slotDuration = TimeSpan.FromMinutes(config.SlotDurationMinutes);

            for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
            {
                foreach (var terminal in terminals)
                {
                    await GenerateDailySlotsAsync(date, terminal, slotDuration, config);
                }
            }
        }

        private async Task GenerateDailySlotsAsync(DateTime date, string terminal,
            TimeSpan slotDuration, SlotConfiguration config)
        {
            // Check if slots already exist for this date/terminal
            if (await _context.AppointmentSlots.AnyAsync(s =>
                    s.SlotDate.Date == date.Date && s.TerminalLocation == terminal))
            {
                return;
            }

            var slots = new List<AppointmentSlot>();
            var currentStart = config.DayStartTime;
            var dayEnd = config.DayEndTime;

            while (currentStart < dayEnd)
            {
                var currentEnd = currentStart.Add(slotDuration);
                if (currentEnd > dayEnd)
                {
                    currentEnd = dayEnd;
                }

                slots.Add(new AppointmentSlot
                {
                    SlotDate = date,
                    StartTime = currentStart,
                    EndTime = currentEnd,
                    TerminalLocation = terminal,
                    MaxTrucks = config.MaxTrucksPerSlot,
                    IsActive = true
                });

                currentStart = currentEnd;
            }

            await _context.AppointmentSlots.AddRangeAsync(slots);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Generated {Count} slots for {Date} at {Terminal}",
                slots.Count, date.ToString("yyyy-MM-dd"), terminal);
        }
    }
}