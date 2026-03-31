using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CsvHelper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TruckSystem.Data;
using TruckSystem.Mappings;
using TruckSystem.Models;
using TruckSystem.Models.MPS;

namespace TruckSystem.Services
{
    public class NetworkFileProcessor
    {
        private readonly IConfiguration _config;
        private readonly ILogger<NetworkFileProcessor> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public NetworkFileProcessor(IConfiguration config, ILogger<NetworkFileProcessor> logger,
            IServiceScopeFactory scopeFactory)
        {
            _config = config;
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

       public Task ProcessFilesAsync(CancellationToken stoppingToken)
    {
        var basePath = AppDomain.CurrentDomain.BaseDirectory;
        var folderPath =Path.Combine(basePath,  _config["SharedFolderSettings:InboundFolder"]);
        var ACVLfolderPath =Path.Combine(basePath,  _config["SharedFolderSettings:ACVLFolder"]);
       // var archivePath = _config["SharedFolderSettings:ArchiveFolder"];
        var archivePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Archived");

        if (!Directory.Exists(folderPath))
        {
            _logger.LogError("Inbound folder not found: " + folderPath);
            return Task.CompletedTask;
        }

        if (!Directory.Exists(archivePath))
        {
            Directory.CreateDirectory(archivePath);
        }

        var files = Directory.GetFiles(folderPath, "*.csv");

        foreach (var file in files)
        {
            try
            {
                using (var reader = new StreamReader(file, Encoding.UTF8))
                using (var csv = new CsvReader(reader))
                {
                    csv.Configuration.CultureInfo = CultureInfo.InvariantCulture;
                    csv.Configuration.HasHeaderRecord = true;
                    csv.Configuration.IgnoreQuotes = false;
                    csv.Configuration.Delimiter = ",";

                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetService<TruckDbContext>();
                        var getMPSLocationID= dbContext.Units.Where(i=>i.UnitName.Contains("MPS")).Select(i=>i.UnitID).FirstOrDefault();
                        var getCountryID=dbContext.Country.Where(i=>i.CountryName.Contains("N/A")).Select(i=>i.CountryID).FirstOrDefault();


                        if (file.Contains("TRUCKVISIT"))
                        {
                            csv.Configuration.RegisterClassMap<TruckVisitDetailMap>();
                            var records = csv.GetRecords<TruckVisitDetail>().ToList();
                            
                            var allowedGroupCodes = new HashSet<string> { "GJT", "GPHY", "RFT", "RFY" };

                            foreach (var record in records)
                            {
                                record.FileName = Path.GetFileName(file);
                                record.DateImported = DateTime.UtcNow;
                                
                                // Define your unique identity logic here
                                var existing = dbContext.TruckVisitDetails.FirstOrDefault(x =>
                                    x.TruckVisitNumber == record.TruckVisitNumber &&
                                    x.Unit == record.TruckLicense && x.Unit==record.Unit);
                                
                                if (existing != null)
                                {
                                    // Update fields
                                    existing.DriverName = record.DriverName;
                                    existing.DriverLiense = record.DriverLiense;
                                    existing.TruckLicense = record.TruckLicense;
                                    existing.FreightKind = record.FreightKind;
                                    existing.VesselRotation = record.VesselRotation;
                                    existing.VesselName = record.VesselName;
                                    existing.VoyageNbr = record.VoyageNbr;
                                    existing.CallNbr = record.CallNbr;
                                    existing.DeliveryOrderNbr = record.DeliveryOrderNbr;
                                    existing.TruckVisitNumber = record.TruckVisitNumber;
                                    existing.PortGateIn = record.PortGateIn;
                                    existing.PortGateOut = record.PortGateOut;
                                    existing.TerminalGateIn = record.TerminalGateIn;
                                    existing.TerminalGateOut = record.TerminalGateOut;
                                    existing.ScanTime = record.ScanTime;
                                    existing.GroupCode = record.GroupCode;
                                    existing.Category = record.Category;
                                    existing.FileName = record.FileName;
                                    existing.DateImported = record.DateImported;
                                    existing.DeliveryOrderNbr = record.DeliveryOrderNbr;
                                    existing.Unit = record.Unit;
                                    existing.ISOCode = record.ISOCode;
                                    // Add any other fields you want to update
                                }
                                else
                                {
                                    dbContext.TruckVisitDetails.Add(record);
                                }

                                
                                if (record.Category?.Trim().ToUpper() == "IMPRT" &&
                                    allowedGroupCodes.Contains(record.GroupCode?.Trim().ToUpper()))
                                {
                                    var groupCode = record.GroupCode?.Trim().ToUpper();
                                    UpdateCTTSystem(record, dbContext, getCountryID, getMPSLocationID,groupCode);
                                } 
                            }
                        }
                        else if (file.Contains("VESSEL"))
                        {
                            csv.Configuration.RegisterClassMap<VesselActivityMap>();
                            var records = csv.GetRecords<VesselActivityReport>().ToList();

                            foreach (var record in records)
                            {
                                record.FileName = Path.GetFileName(file);
                                record.DateImported = DateTime.UtcNow;
                                dbContext.VesselActivityReports.Add(record);
                            }
                        }

                        dbContext.SaveChanges();
                        _logger.LogInformation("Processed: " + file);
                    }
                }

                // Archive the file after processing
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var originalName = Path.GetFileNameWithoutExtension(file);
                var extension = Path.GetExtension(file);
                var newName = $"{originalName}_{timestamp}{extension}";
                
                // Copy to ACVL folder
               var acvlFile = Path.Combine(ACVLfolderPath, newName);
                File.Copy(file, acvlFile);
                _logger.LogInformation("Copied to ACVL folder: " + acvlFile);
                
                // Move to archive folder
                var archiveFile = Path.Combine(archivePath, newName);
                File.Move(file, archiveFile);
                _logger.LogInformation("Archived to: " + archiveFile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing file: " + file);
            }
        }

        return Task.CompletedTask;
    }

        private void UpdateCTTSystem(TruckVisitDetail record, TruckDbContext dbContext, int getCountryID, int getMPSLocationID, string groupCode)
        {
           // var getMPSLocationID= dbContext.Units.Where(i=>i.UnitName.Contains("MPS")).Select(i=>i.UnitID).FirstOrDefault();
           string destination = "";

           switch (groupCode)
           {
               case "GJT":
                   destination = "GJT Terminal";
                   break;
               case "GPHY":
                   destination = "Transit Terminal (Devanning)";
                   break;
               case "RFT":
                   destination = "Reefer Terminal";
                   break;
               case "RFY":
                   destination = "Reefer Terminal";
                   break;
               default:
                   destination = "Unknown";
                   break;
           }
           
            // 1. DRIVER
            var existingDriver = dbContext.TmsDriverRegistrations
                .FirstOrDefault(d =>
                    (d.FirstName + " " + d.LastName).Trim().ToLower() == record.DriverName.Trim().ToLower());

            if (existingDriver == null)
            {
                existingDriver = new TmsDriverRegistration
                {
                    FirstName = record.DriverName?.Split(' ').FirstOrDefault() ?? "Unknown",
                    LastName = record.DriverName?.Split(' ').Skip(1).FirstOrDefault() ?? "Driver",
                    LicenseNo = record.DriverLiense,
                    LicenseExpireDate = DateTime.Now.AddYears(2),
                    CountryID = getCountryID
                };
                dbContext.TmsDriverRegistrations.Add(existingDriver);
                dbContext.SaveChanges();
            }

            // 2. TRUCK
            var existingTruck = dbContext.TmsTruckRegisters
                .FirstOrDefault(t => t.TruckNo == record.TruckLicense);

            if (existingTruck == null)
            {
                existingTruck = new TmsTruckRegister
                {
                    TruckNo = record.TruckLicense,
                    CountryID = getCountryID,
                    AxleType = 2,
                    IsAvailable = true,
                    colour = "White",
                    CompanyName = "Unknown",
                    TinNumber = "N/A"
                };
                dbContext.TmsTruckRegisters.Add(existingTruck);
                dbContext.SaveChanges();
            }

            // 3. TRUCK ENTRY
            var truckEntry = dbContext.TmsTruckEntries
                .FirstOrDefault(e => e.TmsTruckRegisterId == existingTruck.Id &&
                                     e.DateArrival == record.PortGateIn.Value);

            if (truckEntry == null)
            {
                truckEntry = new TmsTruckEntry
                {
                    TmsTruckRegisterId = existingTruck.Id,
                    TmsDriverRegistrationId = existingDriver?.Id,
                    UnitId = getMPSLocationID,
                    DateArrival = record.PortGateIn ?? DateTime.Now,
                   // InterchangeNo = record.TruckVisitNumber,
                    Status = EntryStatus.In_Terminal,
                    Arrival = true
                };
                dbContext.TmsTruckEntries.Add(truckEntry);
                dbContext.SaveChanges();
            }

            // 4. ACTIVITIES
           /* if (record.ScanTime.HasValue)
            {
                dbContext.TmsActivities.Add(new TmsActivity
                {
                    TmsTruckEntryId = truckEntry.Id,
                    ActivityType = ActivityType.ContainerScan,
                    ContainerNumber = record.Unit,
                    UnitId = getMPSLocationID,
                    ActivityDateTime = record.ScanTime.Value,
                    Status = ActivityStatus.Completed
                });
            }

            if (record.TerminalGateIn.HasValue)
            {
                dbContext.TmsActivities.Add(new TmsActivity
                {
                    TmsTruckEntryId = truckEntry.Id,
                    ActivityType = ActivityType.GateIn,
                    ContainerNumber = record.Unit,
                    UnitId = getMPSLocationID,
                    ActivityDateTime = record.TerminalGateIn.Value,
                    Status = ActivityStatus.Completed
                });
            }

            if (record.TerminalGateOut.HasValue)
            {
                dbContext.TmsActivities.Add(new TmsActivity
                {
                    TmsTruckEntryId = truckEntry.Id,
                    ActivityType = ActivityType.ExitTerminalGate,
                    ContainerNumber = record.Unit,
                    UnitId = getMPSLocationID,
                    ActivityDateTime = record.TerminalGateOut.Value,
                    Status = ActivityStatus.Completed
                });
            }
            */
            
            void AddOrUpdateActivity(ActivityType type, DateTime? activityDate)
            {
                if (activityDate.HasValue)
                {
                    var existing = dbContext.TmsActivities.FirstOrDefault(a =>
                        a.TmsTruckEntryId == truckEntry.Id &&
                        a.ActivityType == type &&
                        a.ContainerNumber == record.Unit);

                    if (existing == null)
                    {
                        dbContext.TmsActivities.Add(new TmsActivity
                        {
                            TmsTruckEntryId = truckEntry.Id,
                            ActivityType = type,
                            ContainerNumber = record.Unit,
                            UnitId = getMPSLocationID,
                            ActivityDateTime = activityDate.Value,
                            Status = ActivityStatus.Completed
                        });
                    }
                    else
                    {
                        existing.ActivityDateTime = activityDate.Value;
                        existing.Status = ActivityStatus.Completed;
                        dbContext.TmsActivities.Update(existing);
                    }
                }
            }

            AddOrUpdateActivity(ActivityType.ContainerScan, record.ScanTime);
            AddOrUpdateActivity(ActivityType.GateIn, record.PortGateIn);
            AddOrUpdateActivity(ActivityType.TerminalGateIn, record.TerminalGateIn);
            AddOrUpdateActivity(ActivityType.ExitTerminalGate, record.TerminalGateOut);


            // 5. EXIT TRUCK
          
            
            
            /*if (record.PortGateOut.HasValue)
            {
                dbContext.TmsExitTrucks.Add(new TmsExitTruck
                {
                    TmsTruckEntryId = truckEntry.Id,
                    DateExit = record.PortGateOut,
                    InterchangeNo = record.TruckVisitNumber,
                    ExitStatus = "Exited",
                    DestinationTerminal = destination,
                    Exited = true,
                    DestinationAddedDate = DateTime.Now
                });

                dbContext.TmsInterchanges.Add(new TmsInterchange
                {
                    TmsTruckEntryId = truckEntry.Id,
                    Agency = "N/A",
                    InterchangeNo = record.TruckVisitNumber,
                    AgentId = "N/A",
                    AgentName = "N/A",
                    AgentPhoneNo = "N/A",
                    BLNo = "N/A",
                    GoodDescription = "N/A",
                    SealNumber="N/A",
                    TransferType = "Internal Transfer",
                    ShippingLineReferenceNo="N/A",
                    DONo = record.DeliveryOrderNbr??"N/A",
                    TruckBackNo = record.TruckLicense,
                    FinalDate = record.PortGateOut,
                    Destination = destination,
                    
                    
                    

                });
            }*/
            
            
            if (record.PortGateOut.HasValue)
            {
                var existingExitTruck = dbContext.TmsExitTrucks.FirstOrDefault(e =>
                    e.TmsTruckEntryId == truckEntry.Id &&
                    e.InterchangeNo == record.TruckVisitNumber);

                if (existingExitTruck == null)
                {
                    dbContext.TmsExitTrucks.Add(new TmsExitTruck
                    {
                        TmsTruckEntryId = truckEntry.Id,
                        DateExit = record.PortGateOut,
                        InterchangeNo = record.TruckVisitNumber,
                        ExitStatus = "Loaded",
                        DestinationTerminal = destination,
                        Exited = true,
                        DestinationAddedDate = DateTime.Now
                    });


                    truckEntry.Status = EntryStatus.Completed;
                    dbContext.TmsTruckEntries.Update(truckEntry); 

                }
                else
                {
                    truckEntry.Status = EntryStatus.Completed;
                    dbContext.TmsTruckEntries.Update(truckEntry); 
                }

                var existingInterchange = dbContext.TmsInterchanges.FirstOrDefault(i =>
                    i.TmsTruckEntryId == truckEntry.Id &&
                    i.InterchangeNo == record.TruckVisitNumber);

                if (existingInterchange == null)
                {
                    dbContext.TmsInterchanges.Add(new TmsInterchange
                    {
                        TmsTruckEntryId = truckEntry.Id,
                        Agency = "N/A",
                        InterchangeNo = record.TruckVisitNumber,
                        AgentId = "N/A",
                        AgentName = "N/A",
                        AgentPhoneNo = "N/A",
                        BLNo = "N/A",
                        GoodDescription = "N/A",
                        SealNumber = "N/A",
                        TransferType = "Internal Transfer",
                        ShippingLineReferenceNo = "N/A",
                        DONo = record.DeliveryOrderNbr ?? "N/A",
                        TruckBackNo = record.TruckLicense,
                        FinalDate = record.PortGateOut,
                        Destination = destination
                    });
                }
            }

          /*  int containerSize = 0;
            if (record.ISOCode.StartsWith("22"))
                containerSize = 20;
            else if (record.ISOCode.StartsWith("45"))
                containerSize = 40;
            else
                containerSize = 0;
            // 6. CONTAINER ASSIGNMENT
            dbContext.TmsContainerAssignments.Add(new TmsContainerAssignment
            {
                ContainerID = 0,
                SessionContainerID = 0,
                DeliveryOrderId = 0, // You can look this up based on DeliveryOrderNbr if needed
                containerNo = record.Unit,
               // ContainerSize = 20, // Or derive based on Unit or other info
               ContainerSize = containerSize,
                GateinDate = record.TerminalGateIn ?? DateTime.Now,
                TmsTruckEntryId = truckEntry.Id,
                ContainerLoadingSatus = "Loaded",
                Trasnsferstatus = "InProgress",
                uploadedContainerId = Guid.NewGuid().ToString()
            });*/

          if (record.PortGateIn.HasValue)
          {
              var existingContainer = dbContext.TmsContainerAssignments.FirstOrDefault(c =>
                  c.containerNo == record.Unit &&
                  c.TmsTruckEntryId == truckEntry.Id);

              int containerSize = record.ISOCode.StartsWith("22") ? 20 :
                  record.ISOCode.StartsWith("45") ? 40 : 0;

              if (existingContainer == null)
              {
                  dbContext.TmsContainerAssignments.Add(new TmsContainerAssignment
                  {
                      ContainerID = 0,
                      SessionContainerID = 0,
                      DeliveryOrderId = 0,
                      containerNo = record.Unit,
                      ContainerSize = containerSize,
                      GateinDate = record.TerminalGateIn ?? DateTime.Now,
                      TmsTruckEntryId = truckEntry.Id,
                      ContainerLoadingSatus = "Loaded",
                      Trasnsferstatus = "InProgress",
                      uploadedContainerId = Guid.NewGuid().ToString()
                  });
              }
              else
              {
                  existingContainer.ContainerSize = containerSize;
                  existingContainer.GateinDate = record.TerminalGateIn ?? DateTime.Now;
                  existingContainer.ContainerLoadingSatus = "Loaded";
                  existingContainer.Trasnsferstatus = "InProgress";
                  dbContext.TmsContainerAssignments.Update(existingContainer);
              }

              // Final Save
              dbContext.SaveChanges();
          }
        }

    }
}