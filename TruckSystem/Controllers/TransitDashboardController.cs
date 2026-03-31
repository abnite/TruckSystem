using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TruckSystem.Data;
using TruckSystem.Hubs;
using TruckSystem.ViewModels.TmsReportsViewModels;

namespace TruckSystem.Controllers
{
    public class TransitDashboardController : Controller
    {

        private readonly TruckDbContext _context;
        private readonly IHubContext<TransitHub> _hubContext;

        public TransitDashboardController(TruckDbContext context, IHubContext<TransitHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // GET
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetTransitData()
        {
            var data = await GetTransitDashboardData();
            return Json(data);
        }

        private async Task<List<TransitDashboardViewModel>> GetTransitDashboardData()
        {
            var now = DateTime.UtcNow;
            // var cutoffTime = now.AddHours(-24); // Only show transits from last 24 hours
            var internalTransferInterchanges = _context.TmsInterchanges
                .Where(i => i.TransferType == "Internal Transfer")
                .Select(i => i.InterchangeNo)
                .ToHashSet();

            var transitQuery = _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsTruckRegister)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsDriverRegistration)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.Unit)
                .Where(e => !e.IsDeleted && e.Exited && !_context.TmsTruckEntries.Any(te =>
                                te.InterchangeNo == e.InterchangeNo) &&
                            internalTransferInterchanges
                                .Contains(e
                                    .InterchangeNo) && /*e.TmsTruckEntry.Arrival==false &&e.DateExit >= cutoffTime &&*/
                            !string.IsNullOrEmpty(e.InterchangeNo))
                .OrderByDescending(e => e.DateExit);

            var transitQuery1 = _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsTruckRegister)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsDriverRegistration)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.Unit)
                .Where(e => e.Exited && !string.IsNullOrEmpty(e.InterchangeNo))
                .AsQueryable();
            var transitList2 = await transitQuery.ToListAsync();

            var transitConfigs = await _context.TerminalTransitConfigs
                .Include(c => c.OriginTerminal)
                .Include(c => c.DestinationTerminal)
                .Where(c => c.IsActive)
                .ToListAsync();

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


        [HttpGet]
        public async Task<IActionResult> GetTransitPage(int page = 1, int pageSize = 25, string search = null,
            string status = null)
        {
            var now = DateTime.UtcNow;

            var internalTransferInterchanges = _context.TmsInterchanges
                .Where(i => i.TransferType == "Internal Transfer")
                .Select(i => i.InterchangeNo)
                .ToHashSet();

            // Base query: trucks currently in transit (exited origin, not yet arrived at destination)
            var baseQuery = _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry).ThenInclude(te => te.TmsTruckRegister)
                .Include(e => e.TmsTruckEntry).ThenInclude(te => te.TmsDriverRegistration)
                .Include(e => e.TmsTruckEntry).ThenInclude(te => te.Unit)
                .Where(e =>
                    !e.IsDeleted &&
                    e.Exited &&
                    !_context.TmsTruckEntries.Any(te => te.InterchangeNo == e.InterchangeNo) &&
                    internalTransferInterchanges.Contains(e.InterchangeNo) &&
                    !string.IsNullOrEmpty(e.InterchangeNo))
                .OrderByDescending(e => e.DateExit);

            // Load active transit configs for expected times
            var transitConfigs = await _context.TerminalTransitConfigs
                .Include(c => c.OriginTerminal)
                .Include(c => c.DestinationTerminal)
                .Where(c => c.IsActive)
                .ToListAsync();

            // Materialize to compute status/expected durations (dataset is typically small enough for this)
            var fullList = await baseQuery.ToListAsync();

            // Map to view models (same fields your current endpoint produces)
            var mapped = fullList.Select(t =>
            {
                var config = transitConfigs.FirstOrDefault(c =>
                    c.OriginTerminalId == t.TmsTruckEntry?.UnitId &&
                    c.DestinationTerminal?.UnitName?.Equals(t.DestinationTerminal,
                        StringComparison.OrdinalIgnoreCase) == true);

                var transitTime = now - (t.DateExit ?? now);
                var expectedTime = config != null
                    ? TimeSpan.FromHours(config.ExpectedHours) + TimeSpan.FromMinutes(config.BufferMinutes)
                    : TimeSpan.Zero;

                var totalTransitHours = (int)transitTime.TotalHours;
                var transitMinutes = transitTime.Minutes;

                var totalExpectedHours = (int)expectedTime.TotalHours;
                var expectedMinutes = expectedTime.Minutes;

                string delayDisplay = "-";
                TimeSpan delaySpan = TimeSpan.Zero;
                string statusText = "Unconfigured";

                if (config == null)
                {
                    statusText = "Unconfigured";
                }
                else if (transitTime > expectedTime)
                {
                    delaySpan = transitTime - expectedTime;
                    delayDisplay = $"+{(int)delaySpan.TotalHours}h {delaySpan.Minutes}m";
                    statusText = "Delayed";
                }
                else
                {
                    statusText = "On Time";
                }

                string driverName = "Unknown";
                var dr = t.TmsTruckEntry?.TmsDriverRegistration;
                if (dr != null && !string.IsNullOrEmpty(dr.LastName))
                {
                    var firstInitial = !string.IsNullOrEmpty(dr.FirstName) ? $"{dr.FirstName[0]}." : "";
                    driverName = $"{firstInitial} {dr.LastName}".Trim();
                }

                return new TransitDashboardViewModel
                {
                    TruckNo = t.TmsTruckEntry?.TmsTruckRegister?.TruckNo ?? "N/A",
                    DriverName = driverName,
                    OriginTerminal = t.TmsTruckEntry?.Unit?.UnitName ?? "Unknown",
                    DestinationTerminal = t.DestinationTerminal ?? "Unknown",
                    DepartureTime = t.DateExit ?? now,
                    TransitDuration = transitTime,
                    ExpectedDuration = expectedTime,
                    Status = statusText,
                    DelayDuration = delaySpan,
                    InterchangeNo = t.InterchangeNo ?? "N/A",
                    TransitDurationDisplay = $"{totalTransitHours}h {transitMinutes}m",
                    ExpectedDurationDisplay = (config != null) ? $"{totalExpectedHours}h {expectedMinutes}m" : "N/A",
                    DelayDurationDisplay = delayDisplay
                };
            });

            // Apply search (truck, driver, origin, destination, interchange)
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                mapped = mapped.Where(m =>
                    (m.TruckNo?.IndexOf(s, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
                    (m.DriverName?.IndexOf(s, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
                    (m.OriginTerminal?.IndexOf(s, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
                    (m.DestinationTerminal?.IndexOf(s, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
                    (m.InterchangeNo?.IndexOf(s, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0
                );
            }

            // Optional status filter: "On Time" | "Delayed" | "Unconfigured"
            if (!string.IsNullOrWhiteSpace(status))
            {
                mapped = mapped.Where(m => string.Equals(m.Status, status, StringComparison.OrdinalIgnoreCase));
            }

            // Create summary counts BEFORE paging
            var filteredList = mapped.ToList();
            var summary = new
            {
                total = filteredList.Count,
                onTime = filteredList.Count(x => x.Status == "On Time"),
                delayed = filteredList.Count(x => x.Status == "Delayed"),
                unconfigured = filteredList.Count(x => x.Status == "Unconfigured")
            };

            // Server-side pagination (using your PaginatedList)
            var paged = await TruckSystem.ApplicationClass.PaginatedList<TransitDashboardViewModel>.CreateAsync(
                filteredList.AsQueryable(), page, pageSize);

            return Json(new
            {
                items = paged, // list of VMs for this page
                pagination = new
                {
                    pageIndex = paged.PageIndex,
                    pageSize = paged.PageSize,
                    totalPages = paged.TotalPages,
                    totalItems = paged.TotalItems,
                    firstItemOnPage = paged.FirstItemOnPage,
                    lastItemOnPage = paged.LastItemOnPage
                },
                summary
            });
        }

    }
}