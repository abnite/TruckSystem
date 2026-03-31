using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Interfaces;
using TruckSystem.Models;

namespace TruckSystem.ViewModels
{
    public class ExitEmptyTruckService:IHostedService,IDisposable
    {
        private readonly ILogger<ExitEmptyTruckService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private Timer _timer;
        private readonly TruckSystemAutoConfirmSettings _settings;
       // private readonly ITruckExitProcessor _processor;

        public ExitEmptyTruckService(ILogger<ExitEmptyTruckService> logger, IServiceScopeFactory scopeFactory,IOptions<TruckSystemAutoConfirmSettings> settings)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _settings = settings.Value;
           // _processor = processor;
        }


        public  Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Exit Truck Service running.");

            // The service runs once every day. Adjust the TimeSpan according to your needs.
           // _timer = new Timer(ProcessTruckEntriesExit, null, TimeSpan.Zero, TimeSpan.FromDays(1));
            _timer = new Timer(_ => _ = SafeRunAsync(), null, TimeSpan.Zero, TimeSpan.FromDays(1));

            //_timer = new Timer(ProcessTruckEntriesExit, null, TimeSpan.Zero, TimeSpan.FromMinutes(1));
            return Task.CompletedTask;
        }

        private void ProcessTruckEntriesExit(object state)
        {
            _logger.LogInformation("Checking for Entry trucks without containers at: {Time}", DateTimeOffset.Now);

            using (var scope = _scopeFactory.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<TruckDbContext>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(); // Adjust ApplicationUser to your user class

                var serviceUser = dbContext.Users.FirstOrDefault(u => u.UserName == "services");
                if (serviceUser == null)
                {
                    serviceUser = new ApplicationUser { UserName = "services", LastName = "Truck System Services", 
                        FirstName ="Truck System Services"};
                    IdentityResult results = userManager.CreateAsync(serviceUser, "ertyuiop[123456789").Result;
                  //  dbContext.Users.Add(serviceUser);
                  //  dbContext.SaveChanges();
                  serviceUser = dbContext.Users.FirstOrDefault(u => u.UserName == "services");
                }
                
                var threeDaysAgo = DateTime.Now.AddDays(-3);
                var oneDaysAgo = DateTime.Now.AddDays(-1);
                var truckEntries = dbContext.TruckEntries.Where(i => i.DateArrival <= threeDaysAgo.Date && i.status==false)
                    .ToList();
                var truckEntryTms = dbContext.TmsTruckEntries.Where(i =>i.DateArrival.Date <= oneDaysAgo.Date && i.Status==EntryStatus.In_Terminal).ToList();
               /// var truckEntryOld=dbContext.TruckEntries.Where(i=>i.)

               foreach (var truckEntry in truckEntries)
                {
                    var checkWaitingArea = dbContext.WaitingAreas.Where(i => i.TruckEntryId == truckEntry.TruckEntryId)
                        .Count();
                    var checkAssignContainer=dbContext.ContainerAssignments.Where(i => i.TruckEntryId == truckEntry.TruckEntryId && i.IsDeleted==false)
                        .Count();
                    if (checkWaitingArea == 0 && checkAssignContainer == 0)
                    {
                           var truckRegister = dbContext.TruckRegisters.FirstOrDefault(tr => tr.TruckID == truckEntry.TruckID);
                           if (truckRegister != null)
                           {
                               truckRegister.IsAvailable = true;
                           }
                           truckEntry.status = true;
                           
                           ExitTruck exitTruck = new ExitTruck
                           {
                               TruckEntryId = truckEntry.TruckEntryId,
                               DateExit = truckEntry.DateArrival, // Or any other logic to determine the exit date
                               status = true,
                               CreatedBy = serviceUser, 
                           };
                           dbContext.ExitTrucks.Add(exitTruck);
                           dbContext.SaveChanges();

                    }
                    
                }
                foreach (var truckEntry in truckEntryTms)
                {
                    
                    var checkAssignContainer=dbContext.TmsContainerAssignments.Where(i => i.TmsTruckEntryId == truckEntry.Id && i.IsDeleted==false)
                        .Count();
                    if ( checkAssignContainer == 0)
                    {
                        truckEntry.Status = EntryStatus.Completed;
                           
                        TmsExitTruck exitTruck = new TmsExitTruck
                        {
                            TmsTruckEntryId = truckEntry.Id,
                            DateExit = truckEntry.DateArrival, // Or any other logic to determine the exit date
                            ExitStatus = "Empty",
                            DateAdded = DateTime.UtcNow,
                            AddedBy = serviceUser, 
                            Exited = true,
                         
                           
                           
                        };
                        dbContext.TmsExitTrucks.Add(exitTruck);
                        dbContext.SaveChanges();

                    }
                    
                }
                AutoConfirmOldTruckArrivals(dbContext, serviceUser);
              /* if (_settings.EnableAutoConfirmOldTruckArrivals)
                {
                    AutoConfirmOldTruckArrivals(dbContext, serviceUser);
                }*/
                
               
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Timed Background Service is stopping.");

            _timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
        
        
      /*  private void AutoConfirmOldTruckArrivals(TruckDbContext dbContext, ApplicationUser serviceUser )
        {
            DateTime cutoffDate = new DateTime(2025, 9, 1, 9, 0, 0);
            
            // First get all existing interchange numbers
            var existingInterchangeNos = dbContext.TmsTruckEntries.Select(te => te.InterchangeNo).ToHashSet();


           /* var exitedTrucksToConfirm1 = dbContext.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .Where(e => e.ExitStatus=="Loaded" &&
                    e.IsDeleted==false && e.Exited==true &&
                    e.DateExit <= cutoffDate &&   !dbContext.TmsTruckEntries.Any(te =>
                        te.InterchangeNo == e.InterchangeNo )).ToList(); 
           
           var exitedTrucksToConfirm = dbContext.TmsExitTrucks
               .Include(e => e.TmsTruckEntry)
               .Where(e => e.ExitStatus == "Loaded" &&
                           !e.IsDeleted &&
                           e.Exited &&
                           e.DateExit <= cutoffDate &&
                           !existingInterchangeNos.Contains(e.InterchangeNo)).ToList();
            
          

            foreach (var exit in exitedTrucksToConfirm)
            {
                var truckEntry = exit.TmsTruckEntry;

                if (truckEntry.UnitId == 0) continue;

                var Entry = new TmsTruckEntry
                {
                    TmsDriverRegistrationId = exit.TmsTruckEntry.TmsDriverRegistrationId,
                    TmsTruckRegisterId = exit.TmsTruckEntry.TmsTruckRegisterId,
                    Status = EntryStatus.In_Terminal,
                    DateAdded = exit.DateExit.Value,
                    UnitId = dbContext.Units.Where(i=>i.UnitName== exit.DestinationTerminal).Select(i=>i.UnitID).FirstOrDefault(),
                    
                    AddedBy = serviceUser,
                    InterchangeNo = exit.InterchangeNo,
                };
                

                dbContext.Add(Entry); 
                dbContext.SaveChangesAsync();


                var exitActivity = dbContext.TmsActivities.FirstOrDefault(a =>
                    a.TmsTruckEntryId == truckEntry.Id &&
                    a.ActivityType == ActivityType.ExitPortGate &&
                    a.Status != ActivityStatus.Completed);

                //if (exitActivity == null) continue;
                
                if (exitActivity != null)
                {
                    // Complete Exit Activity
                    exitActivity.Status = ActivityStatus.Completed;
                    exitActivity.Notes = $"Auto-confirmed arrival by background service";
                    exitActivity.ActivityDateTime = DateTime.Now;
                    
                    dbContext.Update(exitActivity);
                }

                // Update truck arrival flag
                truckEntry.Arrival = true;
                dbContext.TmsTruckEntries.Update(truckEntry);

                // Log Destination Entry Activity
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
                dbContext.SaveChanges();
                
                //Exit the Truck
                TmsExitTruck exitTruck = new TmsExitTruck
                {
                    TmsTruckEntryId = Entry.Id,
                    DateExit = Entry.DateArrival, 
                    ExitStatus = "Empty",
                    DateAdded = DateTime.UtcNow,
                    AddedBy = serviceUser, 
                    Exited = true,
                };
                dbContext.TmsExitTrucks.Add(exitTruck);
                dbContext.SaveChanges();
                
                
            }
        }*/

      private void AutoConfirmOldTruckArrivals(TruckDbContext dbContext, ApplicationUser serviceUser)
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
          var exitedTrucksToConfirm1= dbContext.TmsExitTrucks
              .Include(e => e.TmsTruckEntry)
              .ThenInclude(te => te.TmsTruckRegister)
              .Include(e => e.TmsTruckEntry)
              .ThenInclude(te => te.TmsDriverRegistration)
              .Include(e => e.TmsTruckEntry)
              .ThenInclude(te => te.Unit)
              .Where(e =>!e.IsDeleted && e.Exited &&  !dbContext.TmsTruckEntries.Any(te =>
                                          /*te.Arrival==true &&*/
                                          te.InterchangeNo == e.InterchangeNo) &&  internalTransferInterchanges.Contains(e.InterchangeNo)&& e.DateExit <= cutoffDate &&
                                      !string.IsNullOrEmpty(e.InterchangeNo)).ToList();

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
          }
      }
      
      private static int _isRunning = 0;
      private async Task SafeRunAsync()
      {
          if (Interlocked.Exchange(ref _isRunning, 1) == 1) return;
          try
          {
              using (var scope = _scopeFactory.CreateScope())
              {
                  var processor = scope.ServiceProvider.GetRequiredService<ITruckExitProcessor>();
                  var res = await processor.RunAsync().ConfigureAwait(false);
                  _logger.LogInformation("Exit processor: {Message}", res.Message);
              }
          }
          catch (Exception ex)
          {
              _logger.LogError(ex, "Unhandled error running Exit processor.");
          }
          finally
          {
              Interlocked.Exchange(ref _isRunning, 0);
          }
      }

    }
}