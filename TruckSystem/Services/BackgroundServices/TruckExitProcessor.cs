using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TruckSystem.Data;
using TruckSystem.Interfaces;
using TruckSystem.Models;

namespace TruckSystem.Services.BackgroundServices
{
    public class TruckExitProcessor : ITruckExitProcessor
    {
        private static readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1); // prevents overlap
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TruckExitProcessor> _logger;

        public TruckExitProcessor(IServiceScopeFactory scopeFactory, ILogger<TruckExitProcessor> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task<RunResult> RunAsync(CancellationToken ct = default)
        {
            var result = new RunResult();

            if (!await _gate.WaitAsync(0, ct))
            {
                result.Started = false;
                result.Message = "A run is already in progress. Try again shortly.";
                return result;
            }

            result.Started = true;

            try
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<TruckDbContext>();
                    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                    // ensure service user
                    var serviceUser = await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == "services", ct);
                    if (serviceUser == null)
                    {
                        serviceUser = new ApplicationUser
                        {
                            UserName = "services",
                            LastName = "Truck System Services",
                            FirstName = "Truck System Services"
                        };
                        var create = await userManager.CreateAsync(serviceUser, "ertyuiop[123456789");
                        if (!create.Succeeded)
                        {
                            throw new InvalidOperationException("Failed to create 'services' user: " +
                                                                string.Join("; ",
                                                                    create.Errors.Select(e => e.Description)));
                        }

                        serviceUser = await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == "services", ct);
                    }

                    // === your existing logic, trimmed to show structure ===
                    var threeDaysAgo = DateTime.Now.AddDays(-3).Date;
                    var oneDayAgo = DateTime.Now.AddDays(-1).Date;

                    var truckEntries = await dbContext.TruckEntries
                        .Where(i => i.DateArrival.Date <= threeDaysAgo && i.status == false)
                        .ToListAsync(ct);

                    foreach (var truckEntry in truckEntries)
                    {
                        var inWaiting =
                            await dbContext.WaitingAreas.CountAsync(i => i.TruckEntryId == truckEntry.TruckEntryId, ct);
                        var hasAssigns =
                            await dbContext.ContainerAssignments.CountAsync(
                                i => i.TruckEntryId == truckEntry.TruckEntryId && !i.IsDeleted, ct);

                        if (inWaiting == 0 && hasAssigns == 0)
                        {
                            var truckRegister =
                                await dbContext.TruckRegisters.FirstOrDefaultAsync(
                                    tr => tr.TruckID == truckEntry.TruckID,
                                    ct);
                            if (truckRegister != null) truckRegister.IsAvailable = true;

                            truckEntry.status = true;

                            var exitTruck = new ExitTruck
                            {
                                TruckEntryId = truckEntry.TruckEntryId,
                                DateExit = truckEntry.DateArrival,
                                status = true,
                                CreatedBy = serviceUser
                            };

                            dbContext.ExitTrucks.Add(exitTruck);
                            await dbContext.SaveChangesAsync(ct);
                        }
                    }

                    var truckEntryTms = await dbContext.TmsTruckEntries
                        .Where(i => i.DateArrival.Date <= oneDayAgo && i.Status == EntryStatus.In_Terminal)
                        .ToListAsync(ct);

                    foreach (var tms in truckEntryTms)
                    {
                        var hasAssigns = await dbContext.TmsContainerAssignments
                            .CountAsync(i => i.TmsTruckEntryId == tms.Id && !i.IsDeleted, ct);

                        if (hasAssigns == 0)
                        {
                            tms.Status = EntryStatus.Completed;

                            var exitTruck = new TmsExitTruck
                            {
                                TmsTruckEntryId = tms.Id,
                                DateExit = tms.DateArrival,
                                ExitStatus = "Empty",
                                DateAdded = DateTime.UtcNow,
                                AddedBy = serviceUser,
                                Exited = true
                            };

                            dbContext.TmsExitTrucks.Add(exitTruck);
                            await dbContext.SaveChangesAsync(ct);
                        }
                    }

                    // Your AutoConfirmOldTruckArrivals(dbContext, serviceUser) goes here:
                    // Consider making it async and calling await AutoConfirmOldTruckArrivalsAsync(dbContext, serviceUser, ct);
                    
                    await AutoConfirmOldTruckArrivals(dbContext, serviceUser);
                    /* if (_settings.EnableAutoConfirmOldTruckArrivals)
                      {
                          AutoConfirmOldTruckArrivals(dbContext, serviceUser);
                      }*/

                    result.Completed = true;
                    result.Message = "Exit processor completed successfully.";
                }
            }
            
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exit processor failed.");
                result.Completed = false;
                result.Error = ex;
                result.Message = "Exit processor failed: " + ex.Message;
            }
            finally
            {
                _gate.Release();
            }

            return result;
        }

        private async Task<int> AutoConfirmOldTruckArrivals(TruckDbContext dbContext, ApplicationUser serviceUser)
        {
            DateTime cutoffDate = new DateTime(2025, 9, 1, 23, 59, 59);
            // DateTime cutoffDate = _settings.CutoffDate;

            // First get all existing interchange numbers
            var existingInterchangeNos = dbContext.TmsTruckEntries.Select(te => te.InterchangeNo).ToHashSet();

            var internalTransferInterchanges = dbContext.TmsInterchanges
                .Where(i => i.TransferType == "Internal Transfer")
                .Select(i => i.InterchangeNo)
                .ToHashSet();

            // Then fetch trucks to confirm, excluding those already present in truck entries
            var exitedTrucksToConfirm = dbContext.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .AsNoTracking()
                .Where(e => e.ExitStatus == "Loaded" &&
                            !e.IsDeleted &&
                            e.Exited &&
                            e.DateExit <= cutoffDate &&
                            !existingInterchangeNos.Contains(e.InterchangeNo)
                            && internalTransferInterchanges.Contains(e.InterchangeNo)).ToList();
            var exitedTrucksToConfirm1 = dbContext.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsTruckRegister)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsDriverRegistration)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.Unit)
                .Where(e => !e.IsDeleted && e.Exited && !dbContext.TmsTruckEntries.Any(te =>
                                /*te.Arrival==true &&*/
                                te.InterchangeNo == e.InterchangeNo) &&
                            internalTransferInterchanges.Contains(e.InterchangeNo) && e.DateExit <= cutoffDate &&
                            !string.IsNullOrEmpty(e.InterchangeNo)).ToList();

            var processed = 0;
            foreach (var exit in exitedTrucksToConfirm1)
            {
                var truckEntry = exit.TmsTruckEntry;
                if (truckEntry.UnitId == 0) continue;

                var newEntry = new TmsTruckEntry
                {
                    TmsDriverRegistrationId = truckEntry.TmsDriverRegistrationId,
                    TmsTruckRegisterId = truckEntry.TmsTruckRegisterId,
                    Status = EntryStatus.In_Terminal,
                    DateAdded = exit.DateExit.Value,
                    UnitId = dbContext.Units
                        .Where(i => i.UnitName == exit.DestinationTerminal)
                        .Select(i => i.UnitID)
                        .FirstOrDefault(),
                    AddedBy = serviceUser,
                    InterchangeNo = exit.InterchangeNo,
                };

                dbContext.TmsTruckEntries.Add(newEntry);
                dbContext.SaveChanges(); // You can make this SaveChangesAsync() if you make the method async

                var exitActivity = dbContext.TmsActivities.FirstOrDefault(a =>
                    a.TmsTruckEntryId == truckEntry.Id &&
                    a.ActivityType == ActivityType.ExitPortGate &&
                    a.Status != ActivityStatus.Completed);

                if (exitActivity != null)
                {
                    exitActivity.Status = ActivityStatus.Completed;
                    exitActivity.Notes = "Auto-confirmed arrival by background service";
                    exitActivity.ActivityDateTime = DateTime.Now;
                    dbContext.TmsActivities.Update(exitActivity);
                }

                truckEntry.Arrival = true;
                dbContext.TmsTruckEntries.Update(truckEntry);

                var arrivalActivity = new TmsActivity
                {
                    TmsTruckEntryId = truckEntry.Id,
                    ActivityType = ActivityType.DestinationEntry,
                    UnitId = truckEntry.UnitId,
                    ActivityDateTime = DateTime.Now,
                    Status = ActivityStatus.Completed,
                    Notes = "Auto-confirmed arrival (older than 1 Aug 9AM)",
                    DateAdded = DateTime.Now,
                    AddedBy = serviceUser
                };
                dbContext.TmsActivities.Add(arrivalActivity);

                dbContext.SaveChanges(); // Save all updates before exit

                var exitTruck = new TmsExitTruck
                {
                    TmsTruckEntryId = newEntry.Id,
                    DateExit = newEntry.DateArrival,
                    ExitStatus = "Empty",
                    DateAdded = DateTime.UtcNow,
                    AddedBy = serviceUser,
                    Exited = true
                };

                dbContext.TmsExitTrucks.Add(exitTruck);
                dbContext.SaveChanges();

                processed++;
            }

            return processed;
        }

    }
}