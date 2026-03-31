using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels.TmsReportsViewModels;

namespace TruckSystem.Controllers
{
    public class TmsReportsController : Controller
    {
        private readonly TruckDbContext _context;
        private readonly DataHelper _dataHelper;

        public TmsReportsController(TruckDbContext context, DataHelper dataHelper)
        {
            _context = context;
            _dataHelper = dataHelper;
        }

        // GET
        public IActionResult Index()
        {
            return View();
        }

        #region Truck Entry Report

        [HttpGet]
        public async Task<IActionResult> TmsTruckEntryReport(TmsTruckEntryReportViewModel filter)
        {
            // Set default date range if not specified
            if (!filter.EntryDateFrom.HasValue)
            {
                filter.EntryDateFrom = DateTime.Today.AddDays(-7);
            }

            if (!filter.EntryDateTo.HasValue)
            {
                filter.EntryDateTo = DateTime.Today;
            }

            // Get terminals for dropdown
            ViewBag.Terminals = await _context.Units
                .OrderBy(u => u.UnitName)
                .Select(u => new SelectListItem
                {
                    Value = u.UnitID.ToString(),
                    Text = u.UnitName
                })
                .ToListAsync();

            if (Request.Method == "GET" && !Request.QueryString.HasValue)
            {
                // Initial load - return empty form
                return View(filter);
            }

            // Build query
            var query = _context.TmsTruckEntries
                .Include(e => e.TmsTruckRegister)
                .Include(e => e.Unit)
                .Include(e => e.TmsDriverRegistration)
                .Include(e => e.Activities)
                .AsQueryable();

            // Apply filters
            if (filter.EntryDateFrom.HasValue)
            {
                query = query.Where(e => e.DateArrival >= filter.EntryDateFrom.Value);
            }

            if (filter.EntryDateTo.HasValue)
            {
                query = query.Where(e => e.DateArrival <= filter.EntryDateTo.Value.AddDays(1));
            }

            if (filter.TerminalId.HasValue)
            {
                query = query.Where(e => e.UnitId == filter.TerminalId.Value);
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(e => e.Status == filter.Status.Value);
            }

            if (!string.IsNullOrEmpty(filter.TruckNumber))
            {
                query = query.Where(e => e.TmsTruckRegister.TruckNo.Contains(filter.TruckNumber));
            }

            if (!string.IsNullOrEmpty(filter.InterchangeNo))
            {
                query = query.Where(e => e.InterchangeNo.Contains(filter.InterchangeNo));
            }

            if (!string.IsNullOrEmpty(filter.DriverName))
            {
                query = query.Where(e => e.TmsDriverRegistration != null &&
                                         (e.TmsDriverRegistration.FirstName + " " + e.TmsDriverRegistration.LastName)
                                         .Contains(filter.DriverName));
            }

            // Project to view model
            var reportQuery = query.Select(e => new TruckEntryReportItem
                {
                    EntryId = e.Id,
                    EntryDate = e.DateArrival,
                    TruckNumber = e.TmsTruckRegister.TruckNo,
                    Terminal = e.Unit.UnitName,
                    Status = e.Status.ToString(),
                    InterchangeNo = e.InterchangeNo,
                    DriverName = e.TmsDriverRegistration != null
                        ? e.TmsDriverRegistration.FirstName + " " + e.TmsDriverRegistration.LastName
                        : "N/A",
                    LastActivityDate = e.Activities.OrderByDescending(a => a.ActivityDateTime)
                        .Select(a => (DateTime?)a.ActivityDateTime)
                        .FirstOrDefault(),
                    LastActivityType = e.Activities.OrderByDescending(a => a.ActivityDateTime)
                        .Select(a => a.ActivityType.ToString())
                        .FirstOrDefault(),
                    ActivityCount = e.Activities.Count
                })
                .OrderByDescending(e => e.EntryDate);

            // Apply pagination
            filter.Results = await PaginatedList<TruckEntryReportItem>.CreateAsync(
                reportQuery, filter.PageIndex, filter.PageSize);

            return View(filter);
        }

        /*  [HttpGet]
          public async Task<IActionResult> ExportTruckEntriesToExcel(TmsTruckEntryReportViewModel filter)
          {
              // Same query as above but without pagination
              var query = BuildReportQuery(filter);

              var results = await query.ToListAsync();

              // Create Excel package
              using (var package = new ExcelPackage())
              {
                  var worksheet = package.Workbook.Worksheets.Add("Truck Entries");

                  // Add headers
                  worksheet.Cells[1, 1].Value = "Entry Date";
                  worksheet.Cells[1, 2].Value = "Truck Number";
                  worksheet.Cells[1, 3].Value = "Terminal";
                  worksheet.Cells[1, 4].Value = "Status";
                  worksheet.Cells[1, 5].Value = "Interchange No";
                  worksheet.Cells[1, 6].Value = "Driver";
                  worksheet.Cells[1, 7].Value = "Last Activity";
                  worksheet.Cells[1, 8].Value = "Activity Count";

                  // Add data
                  for (int i = 0; i < results.Count; i++)
                  {
                      worksheet.Cells[i + 2, 1].Value = results[i].EntryDate;
                      worksheet.Cells[i + 2, 2].Value = results[i].TruckNumber;
                      worksheet.Cells[i + 2, 3].Value = results[i].Terminal;
                      worksheet.Cells[i + 2, 4].Value = results[i].Status;
                      worksheet.Cells[i + 2, 5].Value = results[i].InterchangeNo;
                      worksheet.Cells[i + 2, 6].Value = results[i].DriverName;
                      worksheet.Cells[i + 2, 7].Value = results[i].LastActivityType + " - " +
                                                        (results[i].LastActivityDate?.ToString("g") ?? "N/A");
                      worksheet.Cells[i + 2, 8].Value = results[i].ActivityCount;
                  }

                  // Auto fit columns
                  worksheet.Cells.AutoFitColumns();

                  // Return file
                  var stream = new MemoryStream(package.GetAsByteArray());
                  return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                      $"TruckEntriesReport_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
              }
          }

          private IQueryable<TruckEntryReportItem> BuildReportQuery(TruckEntryReportViewModel filter)
          {
              // Same query building logic as in TruckEntryReport action
              // ...
              return query.Select(e => new TruckEntryReportItem { ... });
          }*/

        [HttpGet]
        public async Task<IActionResult> TmsTruckDetails(Guid id)
        {
            var truckEntry = await _context.TmsTruckEntries
                .Include(e => e.TmsTruckRegister)
                .Include(e => e.Unit)
                .Include(e => e.TmsDriverRegistration)
                .Include(e => e.Activities)
                .ThenInclude(a => a.Unit)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (truckEntry == null)
            {
                return NotFound();
            }

            // Map to a view model if needed
            var viewModel = new TmsTruckEntryDetailsViewModel
            {
                Id = truckEntry.Id,
                TruckNumber = truckEntry.TmsTruckRegister?.TruckNo,
                Terminal = truckEntry.Unit?.UnitName,
                EntryDate = truckEntry.DateArrival,
                Status = truckEntry.Status.ToString(),
                InterchangeNo = truckEntry.InterchangeNo,
                DriverName = truckEntry.TmsDriverRegistration != null
                    ? $"{truckEntry.TmsDriverRegistration.FirstName} {truckEntry.TmsDriverRegistration.LastName}"
                    : "N/A",
                Activities = truckEntry.Activities
                    .OrderByDescending(a => a.ActivityDateTime)
                    .Select(a => new ActivityViewModel
                    {
                        Type = a.ActivityType.ToString(),
                        DateTime = a.ActivityDateTime,
                        Location = a.Unit?.UnitName,
                        Notes = a.Notes,
                        Status = a.Status.ToString()
                    })
                    .ToList()
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> TmsTruckActivities(Guid entryId, int page = 1, int pageSize = 10)
        {
            var truckEntry = await _context.TmsTruckEntries
                .Include(e => e.TmsTruckRegister)
                .FirstOrDefaultAsync(e => e.Id == entryId);

            if (truckEntry == null)
            {
                return NotFound();
            }

            var activitiesQuery = _context.TmsActivities
                .Where(a => a.TmsTruckEntryId == entryId)
                .Include(a => a.Unit)
                .OrderByDescending(a => a.ActivityDateTime);

            PaginatedList<TmsActivity> paginatedActivities = await PaginatedList<TmsActivity>.CreateAsync(
                activitiesQuery, page, pageSize);

            var viewModel = new TmsTruckEntryActivitiesViewModel
            {
                TruckNumber = truckEntry.TmsTruckRegister?.TruckNo,
                EntryId = entryId,
                Activities = paginatedActivities,
                Status = truckEntry.Status.ToString()
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> TmsTruckEntryExportToExcel(TmsTruckEntryReportViewModel filter)
        {
            // Set default date range if not specified
            if (!filter.EntryDateFrom.HasValue)
            {
                filter.EntryDateFrom = DateTime.Today.AddDays(-7);
            }

            if (!filter.EntryDateTo.HasValue)
            {
                filter.EntryDateTo = DateTime.Today;
            }

            // Build query
            var query = _context.TmsTruckEntries
                .Include(e => e.TmsTruckRegister)
                .Include(e => e.Unit)
                .Include(e => e.TmsDriverRegistration)
                .Include(e => e.Activities)
                .AsQueryable();

            // Apply filters
            if (filter.EntryDateFrom.HasValue)
            {
                query = query.Where(e => e.DateArrival >= filter.EntryDateFrom.Value);
            }

            if (filter.EntryDateTo.HasValue)
            {
                query = query.Where(e => e.DateArrival <= filter.EntryDateTo.Value.AddDays(1));
            }

            if (filter.TerminalId.HasValue)
            {
                query = query.Where(e => e.UnitId == filter.TerminalId.Value);
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(e => e.Status == filter.Status.Value);
            }

            if (!string.IsNullOrEmpty(filter.TruckNumber))
            {
                query = query.Where(e => e.TmsTruckRegister.TruckNo.Contains(filter.TruckNumber));
            }

            if (!string.IsNullOrEmpty(filter.InterchangeNo))
            {
                query = query.Where(e => e.InterchangeNo.Contains(filter.InterchangeNo));
            }

            if (!string.IsNullOrEmpty(filter.DriverName))
            {
                query = query.Where(e => e.TmsDriverRegistration != null &&
                                         (e.TmsDriverRegistration.FirstName + " " + e.TmsDriverRegistration.LastName)
                                         .Contains(filter.DriverName));
            }

            // Project data for Excel export
            var results = await query
                .OrderByDescending(e => e.DateArrival)
                .Select(e => new
                {
                    EntryDate = e.DateArrival,
                    TruckNumber = e.TmsTruckRegister.TruckNo,
                    Terminal = e.Unit.UnitName,
                    Status = e.Status.ToString(),
                    InterchangeNo = e.InterchangeNo,
                    DriverName = e.TmsDriverRegistration != null
                        ? e.TmsDriverRegistration.FirstName + " " + e.TmsDriverRegistration.LastName
                        : "N/A",
                    LastActivityDate = e.Activities.OrderByDescending(a => a.ActivityDateTime)
                        .Select(a => (DateTime?)a.ActivityDateTime)
                        .FirstOrDefault(),
                    LastActivityType = e.Activities.OrderByDescending(a => a.ActivityDateTime)
                        .Select(a => a.ActivityType.ToString())
                        .FirstOrDefault(),
                    ActivityCount = e.Activities.Count
                })
                .ToListAsync();

            // Create Excel package
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Truck Entry Report");

                // Add headers
                worksheet.Cells[1, 1].Value = "Entry Date";
                worksheet.Cells[1, 2].Value = "Truck Number";
                worksheet.Cells[1, 3].Value = "Terminal";
                worksheet.Cells[1, 4].Value = "Status";
                worksheet.Cells[1, 5].Value = "Interchange No";
                worksheet.Cells[1, 6].Value = "Driver Name";
                worksheet.Cells[1, 7].Value = "Last Activity Date";
                worksheet.Cells[1, 8].Value = "Last Activity Type";
                worksheet.Cells[1, 9].Value = "Activity Count";

                // Add data
                for (int i = 0; i < results.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = results[i].EntryDate.ToString("yyyy-MM-dd HH:mm");
                    worksheet.Cells[i + 2, 2].Value = results[i].TruckNumber;
                    worksheet.Cells[i + 2, 3].Value = results[i].Terminal;
                    worksheet.Cells[i + 2, 4].Value = results[i].Status;
                    worksheet.Cells[i + 2, 5].Value = results[i].InterchangeNo;
                    worksheet.Cells[i + 2, 6].Value = results[i].DriverName;
                    worksheet.Cells[i + 2, 7].Value =
                        results[i].LastActivityDate?.ToString("yyyy-MM-dd HH:mm") ?? "N/A";
                    worksheet.Cells[i + 2, 8].Value = results[i].LastActivityType ?? "N/A";
                    worksheet.Cells[i + 2, 9].Value = results[i].ActivityCount;
                }

                // Format the worksheet
                worksheet.Cells.AutoFitColumns();
                worksheet.Cells.Style.Font.Size = 12;
                worksheet.Cells.Style.Font.Name = "Calibri";

                // Set header style
                using (var headerRange = worksheet.Cells[1, 1, 1, 9])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                // Return Excel file as a download
                var stream = new MemoryStream(package.GetAsByteArray());
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"TruckEntryReport_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
        }


        #endregion

        #region Exit Report

        [HttpGet]
        public async Task<IActionResult> TmsTruckExitReport(TmsTruckExitReportViewModel filter)
        {
            // Set default date range if not specified
            if (!filter.ExitDateFrom.HasValue)
            {
                filter.ExitDateFrom = DateTime.Today.AddDays(-7).Date;
            }
            else
            {
                filter.ExitDateFrom = filter.ExitDateFrom.Value.Date; // Ensure it is 00:00:00
            }

            if (!filter.ExitDateTo.HasValue)
            {
                filter.ExitDateTo = DateTime.Today.AddDays(1).Date.AddTicks(-1);
            }
            else
            {
                filter.ExitDateTo =
                    filter.ExitDateTo.Value.Date.AddDays(1).AddTicks(-1); // 23:59:59 of the selected day
            }

            // Get terminals for dropdown
            ViewBag.Terminals = await _context.Units
                .Select(u => u.UnitName)
                .Distinct()
                .ToListAsync();

            if (Request.Method == "GET" && !Request.QueryString.HasValue)
            {
                // Initial load - return empty form
                return View(filter);
            }

            // Build query
            var query = _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .Include(e => e.TmsTruckEntry.Unit)
                .Include(e => e.DestinationTerminal)
                .Include(e => e.TmsTruckEntry.TmsDriverRegistration)
                .AsQueryable();

            // Apply filters
            if (filter.ExitDateFrom.HasValue)
            {
                query = query.Where(e => e.DateExit >= filter.ExitDateFrom.Value);
            }

            if (filter.ExitDateTo.HasValue)
            {
                query = query.Where(e => e.DateExit <= filter.ExitDateTo.Value);
            }

            if (!string.IsNullOrEmpty(filter.Terminal))
            {
                query = query.Where(e => e.TmsTruckEntry.Unit.UnitName == filter.Terminal);
            }

            if (!string.IsNullOrEmpty(filter.ExitStatus))
            {
                query = query.Where(e => e.ExitStatus == filter.ExitStatus);
            }

            if (!string.IsNullOrEmpty(filter.TruckNumber))
            {
                query = query.Where(e => e.TmsTruckEntry.TmsTruckRegister.TruckNo.Contains(filter.TruckNumber));
            }

            if (!string.IsNullOrEmpty(filter.InterchangeNo))
            {
                query = query.Where(e => e.InterchangeNo.Contains(filter.InterchangeNo));
            }

            if (!string.IsNullOrEmpty(filter.DestinationTerminal))
            {
                query = query.Where(e => e.DestinationTerminal == filter.DestinationTerminal);
            }

            // Execute query and map to view model
            filter.Results = await query
                .OrderByDescending(e => e.DateExit)
                .Select(e => new TruckExitReportItem
                {
                    TruckEntryId = e.TmsTruckEntry.Id,
                    ExitDate = e.DateExit.Value,
                    TruckNumber = e.TmsTruckEntry.TmsTruckRegister.TruckNo,
                    Terminal = e.TmsTruckEntry.Unit.UnitName,
                    ExitStatus = e.ExitStatus,
                    InterchangeNo = e.InterchangeNo,
                    DestinationTerminal = e.DestinationTerminal,
                    DriverName = e.TmsTruckEntry.TmsDriverRegistration != null
                        ? e.TmsTruckEntry.TmsDriverRegistration.FirstName + " " +
                          e.TmsTruckEntry.TmsDriverRegistration.LastName
                        : "N/A",
                    ContainerNumbers = _context.TmsContainerAssignments
                        .Count(c => c.TmsTruckEntryId == e.TmsTruckEntryId).ToString()
                })
                .ToListAsync();

            return View(filter);
        }

        [HttpGet]
        public async Task<IActionResult> GetContainerDetails(Guid truckEntryId)
        {
            var containers = await _context.TmsContainerAssignments
                .Where(c => c.TmsTruckEntryId == truckEntryId)
                .Select(c => new
                {
                    c.containerNo,
                    c.ContainerSize,
                    c.ContainerLoadingSatus,
                    c.GateinDate
                })
                .ToListAsync();

            return Json(containers);
        }


        [HttpGet]
        public async Task<IActionResult> TmsExitTruckExportToExcel(TmsTruckExitReportViewModel filter)
        {
            // Set default date range if not specified
            if (!filter.ExitDateFrom.HasValue)
            {
                filter.ExitDateFrom = DateTime.Today.AddDays(-7).Date;
            }
            else
            {
                filter.ExitDateFrom = filter.ExitDateFrom.Value.Date;
            }

            if (!filter.ExitDateTo.HasValue)
            {
                filter.ExitDateTo = DateTime.Today.AddDays(1).Date.AddTicks(-1);
            }
            else
            {
                filter.ExitDateTo = filter.ExitDateTo.Value.Date.AddDays(1).AddTicks(-1);
            }

            // Build query
            var query = _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .Include(e => e.TmsTruckEntry.Unit)
                .Include(e => e.DestinationTerminal)
                .Include(e => e.TmsTruckEntry.TmsDriverRegistration)
                .AsQueryable();

            // Apply filters
            if (filter.ExitDateFrom.HasValue)
                query = query.Where(e => e.DateExit >= filter.ExitDateFrom);

            if (filter.ExitDateTo.HasValue)
                query = query.Where(e => e.DateExit <= filter.ExitDateTo);

            if (!string.IsNullOrEmpty(filter.Terminal))
                query = query.Where(e => e.TmsTruckEntry.Unit.UnitName == filter.Terminal);

            if (!string.IsNullOrEmpty(filter.ExitStatus))
                query = query.Where(e => e.ExitStatus == filter.ExitStatus);

            if (!string.IsNullOrEmpty(filter.TruckNumber))
                query = query.Where(e => e.TmsTruckEntry.TmsTruckRegister.TruckNo.Contains(filter.TruckNumber));

            if (!string.IsNullOrEmpty(filter.InterchangeNo))
                query = query.Where(e => e.InterchangeNo.Contains(filter.InterchangeNo));

            if (!string.IsNullOrEmpty(filter.DestinationTerminal))
                query = query.Where(e => e.DestinationTerminal == filter.DestinationTerminal);

            // Execute query and prepare results
            var results = await query
                .OrderByDescending(e => e.DateExit)
                .Select(e => new
                {
                    ExitDate = e.DateExit,
                    TruckNumber = e.TmsTruckEntry.TmsTruckRegister.TruckNo,
                    Terminal = e.TmsTruckEntry.Unit.UnitName,
                    ExitStatus = e.ExitStatus,
                    InterchangeNo = e.InterchangeNo,
                    DestinationTerminal = e.DestinationTerminal,
                    DriverName = e.TmsTruckEntry.TmsDriverRegistration != null
                        ? e.TmsTruckEntry.TmsDriverRegistration.FirstName + " " +
                          e.TmsTruckEntry.TmsDriverRegistration.LastName
                        : "N/A",
                    Containers = string.Join(", ", _context.TmsContainerAssignments
                        .Where(c => c.TmsTruckEntryId == e.TmsTruckEntryId)
                        .Select(c => c.containerNo)
                        .ToList())
                })
                .ToListAsync();

            // Create Excel package
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Truck Exit Report");

                // Add headers
                worksheet.Cells[1, 1].Value = "Exit Date";
                worksheet.Cells[1, 2].Value = "Truck Number";
                worksheet.Cells[1, 3].Value = "Terminal";
                worksheet.Cells[1, 4].Value = "Exit Status";
                worksheet.Cells[1, 5].Value = "Interchange No";
                worksheet.Cells[1, 6].Value = "Destination Terminal";
                worksheet.Cells[1, 7].Value = "Driver Name";
                worksheet.Cells[1, 8].Value = "Containers";

                // Add data
                for (int i = 0; i < results.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = results[i].ExitDate?.ToString("yyyy-MM-dd HH:mm");
                    worksheet.Cells[i + 2, 2].Value = results[i].TruckNumber;
                    worksheet.Cells[i + 2, 3].Value = results[i].Terminal;
                    worksheet.Cells[i + 2, 4].Value = results[i].ExitStatus;
                    worksheet.Cells[i + 2, 5].Value = results[i].InterchangeNo;
                    worksheet.Cells[i + 2, 6].Value = results[i].DestinationTerminal;
                    worksheet.Cells[i + 2, 7].Value = results[i].DriverName;
                    worksheet.Cells[i + 2, 8].Value = results[i].Containers;
                }

                // Format the worksheet
                worksheet.Cells.AutoFitColumns();
                worksheet.Cells.Style.Font.Size = 12;
                worksheet.Cells.Style.Font.Name = "Calibri";

                // Set header style
                using (var headerRange = worksheet.Cells[1, 1, 1, 8])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                // Return Excel file as a download
                var stream = new MemoryStream(package.GetAsByteArray());
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"TruckExitReport_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
        }


        #endregion

        #region Truck Movement Duration

        [HttpGet]
        public async Task<IActionResult> TruckMovementReport(TmsTruckMovementReportViewModel filter)
        {
            // Set default date range if not specified
            if (!filter.FromDate.HasValue) filter.FromDate = DateTime.Today.AddDays(-7);
            if (!filter.ToDate.HasValue) filter.ToDate = DateTime.Today;

            // Get terminals for dropdown
            ViewBag.Terminals = await _context.Units
                .Select(u => new SelectListItem { Value = u.UnitID.ToString(), Text = u.UnitName })
                .ToListAsync();

            if (Request.Method == "GET" && !Request.QueryString.HasValue)
                return View(filter);

            // 1. Get all exit records (departures) with their origin entry info
            var exits = await _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(e => e.TmsTruckRegister)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(e => e.Unit)
                .Where(e => e.DateExit >= filter.FromDate && e.DateExit <= filter.ToDate.Value.AddDays(1))
                .ToListAsync();

            // 2. Get all destination entries that match the exit interchange numbers
            var interchangeNumbers = exits.Select(e => e.InterchangeNo).Distinct().ToList();
            var destinationEntries = await _context.TmsTruckEntries
                .Include(e => e.Unit)
                .Include(e => e.Activities) // Include all activities
                .Where(e => interchangeNumbers.Contains(e.InterchangeNo))
                .ToListAsync();


            var filteredDestinationEntries = destinationEntries.Select(e => new
            {
                TruckEntry = e,
                DestinationActivity = e.Activities.FirstOrDefault(a => a.ActivityType == ActivityType.DestinationEntry)
            }).ToList();

            // 3. Build complete movement records
            var movements = exits.Select(exit =>
            {
                var originEntry = exit.TmsTruckEntry;
                var destinationEntryData =
                    filteredDestinationEntries.FirstOrDefault(e => e.TruckEntry.InterchangeNo == exit.InterchangeNo);
                var destinationEntry = destinationEntryData?.DestinationActivity;

                return new TruckMovementReportItem
                {
                    TruckNumber = originEntry.TmsTruckRegister.TruckNo,
                    InterchangeNo = exit.InterchangeNo,
                    OriginTerminal = originEntry.Unit.UnitName,
                    OriginEntryTime = originEntry.DateArrival,
                    OriginExitTime = exit.DateExit.Value,
                    TimeInOriginTerminal = FormatDuration(originEntry.DateArrival, exit.DateExit),

                    DestinationTerminal = exit.DestinationTerminal,
                    DestinationEntryTime = destinationEntry?.ActivityDateTime,
                    TimeToDestination = destinationEntry != null
                        ? FormatDuration(exit.DateExit.Value, destinationEntry.ActivityDateTime)
                        : "N/A",

                    Status = destinationEntry != null ? "Completed" : "In Transit"
                };
            }).ToList();

            // 4. Apply filtering
            if (filter.TerminalId.HasValue)
            {
                movements = movements.Where(m =>
                        m.OriginTerminal == filter.TerminalId.ToString() ||
                        m.DestinationTerminal == filter.TerminalId.ToString())
                    .ToList();
            }

            if (!string.IsNullOrEmpty(filter.TruckNumber))
            {
                movements = movements.Where(m => m.TruckNumber.Contains(filter.TruckNumber))
                    .ToList();
            }

            // 5. Apply pagination
            var totalCount = movements.Count;
            var items = movements
                .OrderByDescending(m => m.OriginEntryTime)
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            filter.Results =
                new PaginatedList<TruckMovementReportItem>(items, totalCount, filter.PageIndex, filter.PageSize);

            return View(filter);
        }

        private string FormatDuration(DateTime start, DateTime end)
        {
            var duration = end - start;
            if (duration.TotalHours < 1)
                return $"{(int)duration.TotalMinutes} minutes";
            if (duration.TotalHours < 24)
                return $"{(int)duration.TotalHours}h {duration.Minutes}m";
            return $"{(int)duration.TotalDays}d {duration.Hours}h";
        }

        private DateTime? GetDestinationEntryTime(Guid entryId)
        {
            return _context.TmsActivities
                .Where(a => a.TmsTruckEntryId == entryId &&
                            a.ActivityType == ActivityType.DestinationEntry)
                .Select(a => (DateTime?)a.ActivityDateTime)
                .FirstOrDefault();
        }

        private string FormatDuration(DateTime start, DateTime? end)
        {
            if (!end.HasValue) return "N/A";

            var duration = end.Value - start;
            if (duration.TotalMinutes < 60)
            {
                return $"{(int)duration.TotalMinutes} mins";
            }
            else
            {
                return $"{(int)duration.TotalHours}h {duration.Minutes}m";
            }
        }

        #endregion

        #region Trucks In Transit

        public async Task<IActionResult> TmsTrucksInTransit(string searchString, int? pageNumber, int pageSize = 10)
        {
            var userTerminalId = _dataHelper.getUserLocation();

            if (userTerminalId == null)
            {
                return Unauthorized();
            }

            // Get trucks that exited from this terminal but haven't arrived at destination
            var transitQuery = _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsTruckRegister)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsDriverRegistration)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.Unit) // Departure terminal
                .Where(e => e.TmsTruckEntry.UnitId == userTerminalId &&
                            e.Exited &&
                            !_context.TmsTruckEntries.Any(te =>
                                te.InterchangeNo == e.InterchangeNo &&
                                te.Unit.UnitName == e.DestinationTerminal))
                .OrderBy(e => e.DateExit)
                .Select(e => new TmsTransitTruckViewModel
                {
                    ExitRecord = e,
                    TruckNo = e.TmsTruckEntry.TmsTruckRegister.TruckNo,
                    DriverName = e.TmsTruckEntry.TmsDriverRegistration.FirstName + " " +
                                 e.TmsTruckEntry.TmsDriverRegistration.FirstName,
                    DepartureTerminal = e.TmsTruckEntry.Unit.UnitName,
                    DepartureTime = e.DateExit.Value,
                    InterchangeNo = e.InterchangeNo,
                    DestinationTerminal = e.DestinationTerminal
                })
                .AsQueryable();

            // Search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                transitQuery = transitQuery.Where(e =>
                    e.TruckNo.Contains(searchString) ||
                    e.DriverName.Contains(searchString) ||
                    e.InterchangeNo.Contains(searchString) ||
                    e.DestinationTerminal.Contains(searchString));
            }

            var paginatedTransit = await PaginatedList<TmsTransitTruckViewModel>.CreateAsync(
                transitQuery.AsNoTracking(),
                pageNumber ?? 1,
                pageSize);

            return View(paginatedTransit);
        }

        public async Task<IActionResult> CheckArrivalStatus(string interchangeNo)
        {
            // Check if there's an entry record with this interchange number
            var arrivalEntry = await _context.TmsTruckEntries
                .Include(e => e.Unit)
                .Include(e => e.TmsTruckRegister)
                .FirstOrDefaultAsync(e => e.InterchangeNo == interchangeNo);

            // Get the exit record
            var exitRecord = await _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsTruckRegister)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.Unit)
                .FirstOrDefaultAsync(e => e.InterchangeNo == interchangeNo);

            if (arrivalEntry != null)
            {
                // Truck has arrived at destination
                return View("ArrivalStatus", new TmsArrivalStatusViewModel
                {
                    HasArrived = true,
                    ArrivalEntry = arrivalEntry,
                    ExitRecord = exitRecord,
                    InterchangeNo = interchangeNo
                });
            }

            // Still in transit
            return View("ArrivalStatus", new TmsArrivalStatusViewModel
            {
                HasArrived = false,
                ExitRecord = exitRecord,
                InterchangeNo = interchangeNo
            });
        }

        //Global 
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> GlobalTrucksInTransit(
            string searchString,
            string terminalFilter,
            string statusFilter,
            int? pageNumber,
            int pageSize = 10)
        {
            // Fetch available terminals for the filter dropdown
            ViewBag.Terminals = await _context.Units
                .Where(u => u.UnitName.Contains("Terminal"))
                .OrderBy(u => u.UnitName)
                .Select(u => u.UnitName)
                .ToListAsync();

            // Base query for trucks in transit - now including TerminalTransitConfigs
            var transitQuery = _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsTruckRegister)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsDriverRegistration)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.Unit)
                .Where(e => e.Exited && !string.IsNullOrEmpty(e.InterchangeNo))
                .AsQueryable();

            // Apply Terminal Filter
            if (!string.IsNullOrEmpty(terminalFilter))
            {
                transitQuery = transitQuery.Where(t =>
                    t.TmsTruckEntry.Unit.UnitName == terminalFilter ||
                    t.DestinationTerminal == terminalFilter);
            }

            // Apply Search Filter
            if (!string.IsNullOrEmpty(searchString))
            {
                transitQuery = transitQuery.Where(t =>
                    t.TmsTruckEntry.TmsTruckRegister.TruckNo.Contains(searchString) ||
                    (t.TmsTruckEntry.TmsDriverRegistration.FirstName + " " +
                     t.TmsTruckEntry.TmsDriverRegistration.LastName).Contains(searchString) ||
                    t.InterchangeNo.Contains(searchString) ||
                    t.TmsTruckEntry.Unit.UnitName.Contains(searchString) ||
                    t.DestinationTerminal.Contains(searchString));
            }

            // Load transit configurations with their terminals
            var transitConfigs = await _context.TerminalTransitConfigs
                .Include(c => c.OriginTerminal)
                .Include(c => c.DestinationTerminal)
                .Where(c => c.IsActive)
                .ToListAsync();

            // Load the filtered list
            var transitList = await transitQuery
                .OrderByDescending(e => e.DateExit)
                .ToListAsync();

            // Project to view model with proper config matching
            var finalList = transitList.Select(t =>
            {
                // Find matching config by comparing terminal IDs
                var config = transitConfigs.FirstOrDefault(c =>
                    c.OriginTerminalId == t.TmsTruckEntry.UnitId &&
                    c.DestinationTerminal.UnitName.Equals(t.DestinationTerminal, StringComparison.OrdinalIgnoreCase));

                return new GlobalTransitViewModel
                {
                    ExitRecord = t,
                    TruckNo = t.TmsTruckEntry?.TmsTruckRegister?.TruckNo ?? "N/A",
                    DriverName = t.TmsTruckEntry?.TmsDriverRegistration != null
                        ? $"{t.TmsTruckEntry.TmsDriverRegistration.FirstName} {t.TmsTruckEntry.TmsDriverRegistration.LastName}"
                        : "Unknown",
                    DepartureTerminal = t.TmsTruckEntry?.Unit?.UnitName ?? "Unknown",
                    DepartureTime = t.DateExit.Value,
                    InterchangeNo = t.InterchangeNo ?? "N/A",
                    DestinationTerminal = t.DestinationTerminal ?? "Unknown",
                    TransitTime = DateTime.UtcNow - t.DateExit.Value,
                    TransitConfig = config
                };
            }).ToList();

            // Apply Status Filter (in-memory)
            if (!string.IsNullOrEmpty(statusFilter))
            {
                switch (statusFilter.ToLower())
                {
                    case "delayed":
                        finalList = finalList.Where(t => t.Status == "Delayed").ToList();
                        break;
                    case "ontime":
                        finalList = finalList.Where(t => t.Status == "On Time").ToList();
                        break;
                    case "unconfigured":
                        finalList = finalList.Where(t => t.Status == "Unconfigured").ToList();
                        break;
                }
            }

            // Apply Pagination
            var paginatedList = new PaginatedList<GlobalTransitViewModel>(
                finalList.Skip((pageNumber ?? 1 - 1) * pageSize).Take(pageSize).ToList(),
                finalList.Count,
                pageNumber ?? 1,
                pageSize);

            // Set view data for filters
            ViewData["CurrentFilter"] = searchString;
            ViewData["TerminalFilter"] = terminalFilter;
            ViewData["StatusFilter"] = statusFilter;

            return View(paginatedList);
        }




        #endregion
    }
}
