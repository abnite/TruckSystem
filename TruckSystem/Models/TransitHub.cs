using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels.TmsReportsViewModels;

namespace TruckSystem.Hubs
{
    public class TransitHub : Hub
    {
        private readonly TruckDbContext _context;

        public TransitHub(TruckDbContext context)
        {
            _context = context;
        }

        public async Task GetInitialData()
        {
            var data = await GetTransitData();
            await Clients.Caller.SendAsync("ReceiveInitialData", data);
        }

        private async Task<List<TransitDashboardViewModel>> GetTransitData()
        {
            var now = DateTime.UtcNow;
            var cutoffTime = now.AddHours(-24); // Only show transits from last 24 hours

            // Base query for trucks that exited but haven't arrived
            var transitQuery = _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsTruckRegister)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsDriverRegistration)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.Unit)
                .Where(e => e.Exited && e.DateExit >= cutoffTime &&
                            !string.IsNullOrEmpty(e.InterchangeNo))
                .OrderByDescending(e => e.DateExit);

            // Load transit configurations with their terminals
            var transitConfigs = await _context.TerminalTransitConfigs
                .Include(c => c.OriginTerminal)
                .Include(c => c.DestinationTerminal)
                .Where(c => c.IsActive)
                .ToListAsync();

            // Execute the query and project to view models
            var transitList = await transitQuery.ToListAsync();

            return transitList.Select(t =>
{
    var config = transitConfigs.FirstOrDefault(c =>
        c.OriginTerminalId == t.TmsTruckEntry.UnitId &&
        c.DestinationTerminal.UnitName.Equals(t.DestinationTerminal, StringComparison.OrdinalIgnoreCase));

    var transitTime = now - t.DateExit.Value;
    var expectedTime = config != null
        ? TimeSpan.FromHours(config.ExpectedHours) + TimeSpan.FromMinutes(config.BufferMinutes)
        : TimeSpan.Zero;

    // Calculate total hours and minutes for display
    var totalTransitHours = (int)transitTime.TotalHours;
    var transitMinutes = transitTime.Minutes;
    
    var totalExpectedHours = (int)expectedTime.TotalHours;
    var expectedMinutes = expectedTime.Minutes;
    
    // Calculate delay display only if there is a delay
    string delayDisplay = "-";
    if (config != null && transitTime > expectedTime)
    {
        var delay = transitTime - expectedTime;
        delayDisplay = $"+{(int)delay.TotalHours}h {delay.Minutes}m";
    }

    return new TransitDashboardViewModel
    {
        TruckNo = t.TmsTruckEntry?.TmsTruckRegister?.TruckNo ?? "N/A",
        DriverName = t.TmsTruckEntry?.TmsDriverRegistration != null
            ? $"{t.TmsTruckEntry.TmsDriverRegistration.FirstName[0]}. {t.TmsTruckEntry.TmsDriverRegistration.LastName}"
            : "Unknown",
        OriginTerminal = t.TmsTruckEntry?.Unit?.UnitName ?? "Unknown",
        DestinationTerminal = t.DestinationTerminal ?? "Unknown",
        DepartureTime = t.DateExit.Value,
        TransitDuration = transitTime,
        ExpectedDuration = expectedTime,
        Status = config == null ? "Unconfigured" :
            transitTime > expectedTime ? "Delayed" : "On Time",
        DelayDuration = config != null && transitTime > expectedTime
            ? transitTime - expectedTime
            : TimeSpan.Zero,
        InterchangeNo = t.InterchangeNo ?? "N/A",
        TransitDurationDisplay = $"{totalTransitHours}h {transitMinutes}m",
        ExpectedDurationDisplay = config != null 
            ? $"{totalExpectedHours}h {expectedMinutes}m" 
            : "N/A",
        DelayDurationDisplay = delayDisplay
    };
}).ToList();
        }
    }
}