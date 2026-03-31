using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BarcodeLib;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Utilities;
using QRCoder;
using TruckSystem.ApplicationClass;
using TruckSystem.Conbis;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels;
using TruckSystem.ViewModels.TmsReportsViewModels;

namespace TruckSystem.Controllers
{
    [Authorize]
    public class TmsExitTruckController : Controller
    {
        private readonly TruckDbContext _db;
        private readonly ConbisproContext _cdb;
        private readonly DataHelper _dataHelper;

        public TmsExitTruckController(
            TruckDbContext db,
            ConbisproContext cdb,
            DataHelper dataHelper)
        {
            _db = db;
            _cdb = cdb;
            _dataHelper = dataHelper;
        }

        // GET
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = "TruckInterchangePolicy")]
        public IActionResult Interchange()
        {
            try
            {
                var locationId = _dataHelper.getUserLocation();
                var isAdmin = _dataHelper.IsCurrentUserAdmin();

                var query = _db.TmsTruckEntries
                    .Include(t => t.TmsTruckRegister)
                    .Where(t => t.Status == EntryStatus.In_Terminal && t.IsDeleted == false);

                if (!isAdmin)
                {
                    query = query.Where(t => t.UnitId == locationId);
                }

                var availableTrucks = _db.TmsTruckEntries
                    .Include(t => t.TmsTruckRegister)
                    .Where(t => t.Status == EntryStatus.In_Terminal && t.IsDeleted == false)
                    .Where(t => isAdmin || t.UnitId == locationId)
                    .Select(t => new TruckViewModel
                    {
                        TruckNo = t.TmsTruckRegister.TruckNo,
                        TruckId = t.TmsTruckRegister.Id
                    })
                    .Distinct()
                    .ToList();

                ViewBag.AvailableTrucks = availableTrucks;

                return View(new TmsInterchangeViewModel());
            }
            catch (Exception ex)
            {
                // Log error
                return View(new TmsInterchangeViewModel { ErrorMessage = "Error loading available trucks" });
            }
        }
        
        [Authorize(Policy = "TruckInterchangePolicy")]
        [HttpPost]
        public async Task<IActionResult> SearchTruckInterchange(TmsInterchangeSearchModel model)
        {
            var locationId = _dataHelper.getUserLocation();
            var isAdmin = _dataHelper.IsCurrentUserAdmin();
            var availableTrucks = _db.TmsTruckEntries
                .Include(t => t.TmsTruckRegister)
                .Where(t => t.Status == EntryStatus.In_Terminal && t.IsDeleted == false)
                .Where(t => isAdmin || t.UnitId == locationId)
                .Select(t => new TruckViewModel
                {
                    TruckNo = t.TmsTruckRegister.TruckNo,
                    TruckId = t.TmsTruckRegister.Id
                })
                .Distinct()
                .ToList();
            if (!ModelState.IsValid)
            {
                ViewBag.AvailableTrucks = availableTrucks;
                return View("Interchange", new TmsInterchangeViewModel { ErrorMessage = "Invalid truck number" });
            }

            try
            {
                //  var locationId = _dataHelper.getUserLocation();
                //var isAdmin = _dataHelper.IsCurrentUserAdmin();

                // Get truck information
                var truck = await _db.TmsTruckRegisters
                    .FirstOrDefaultAsync(t => t.TruckNo == model.TruckNo && !t.IsDeleted);

                if (truck == null)
                {
                    ViewBag.AvailableTrucks = availableTrucks;
                    return View("Interchange", new TmsInterchangeViewModel
                    {
                        ErrorMessage = $"{model.TruckNo} not found in the system"
                    });
                }

                // Get current truck entry
                var truckEntry = await _db.TmsTruckEntries
                    .Include(t => t.TmsTruckRegister)
                    .Include(t => t.TmsDriverRegistration)
                    .FirstOrDefaultAsync(t => t.TmsTruckRegisterId == truck.Id &&
                                              (t.Status == EntryStatus.In_Terminal) &&
                                              t.IsDeleted == false &&
                                              (isAdmin || t.UnitId == locationId));

                if (truckEntry == null)
                {
                    ViewBag.AvailableTrucks = availableTrucks;
                    return View("Interchange", new TmsInterchangeViewModel
                    {
                        ErrorMessage = $"{model.TruckNo} is not currently at the terminal"
                    });
                }

                ViewBag.AvailableTrucks = availableTrucks;
                // Prepare view model
                var viewModel = await BuildInterchangeViewModel(truckEntry.Id);

                return View("Interchange", viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.AvailableTrucks = availableTrucks;
                // Log error
                return View("Interchange", new TmsInterchangeViewModel
                {
                    ErrorMessage = "An error occurred while processing your request"
                });
            }
        }

        [Authorize(Policy = "TruckInterchangePolicy")]
        [HttpGet]
        public async Task<IActionResult> SearchTruckInterchangeFromCondition(string truckNo)
        {
            var locationId = _dataHelper.getUserLocation();
            var isAdmin = _dataHelper.IsCurrentUserAdmin();
            var availableTrucks = _db.TmsTruckEntries
                .Include(t => t.TmsTruckRegister)
                .Where(t => t.Status == EntryStatus.In_Terminal && t.IsDeleted == false)
                .Where(t => isAdmin || t.UnitId == locationId)
                .Select(t => new TruckViewModel
                {
                    TruckNo = t.TmsTruckRegister.TruckNo,
                    TruckId = t.TmsTruckRegister.Id
                })
                .Distinct()
                .ToList();
            if (!ModelState.IsValid)
            {


                ViewBag.AvailableTrucks = availableTrucks;
                return View("Interchange", new TmsInterchangeViewModel { ErrorMessage = "Invalid truck number" });
            }

            try
            {
                //  var locationId = _dataHelper.getUserLocation();
                //var isAdmin = _dataHelper.IsCurrentUserAdmin();

                // Get truck information
                var truck = await _db.TmsTruckRegisters
                    .FirstOrDefaultAsync(t => t.TruckNo == truckNo && !t.IsDeleted);

                if (truck == null)
                {
                    ViewBag.AvailableTrucks = availableTrucks;
                    return View("Interchange", new TmsInterchangeViewModel
                    {
                        ErrorMessage = $"{truckNo} not found in the system"
                    });
                }

                // Get current truck entry
                var truckEntry = await _db.TmsTruckEntries
                    .Include(t => t.TmsTruckRegister)
                    .Include(t => t.TmsDriverRegistration)
                    .FirstOrDefaultAsync(t => t.TmsTruckRegisterId == truck.Id &&
                                              (t.Status == EntryStatus.In_Terminal) &&
                                              t.IsDeleted == false &&
                                              (isAdmin || t.UnitId == locationId));

                if (truckEntry == null)
                {
                    ViewBag.AvailableTrucks = availableTrucks;
                    return View("Interchange", new TmsInterchangeViewModel
                    {
                        ErrorMessage = $"{truckNo} is not currently at the terminal"
                    });
                }

                ViewBag.AvailableTrucks = availableTrucks;
                // Prepare view model
                var viewModel = await BuildInterchangeViewModel(truckEntry.Id);

                return View("Interchange", viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.AvailableTrucks = availableTrucks;
                // Log error
                return View("Interchange", new TmsInterchangeViewModel
                {
                    ErrorMessage = "An error occurred while processing your request"
                });
            }
        }

        /*  private async Task<TmsInterchangeViewModel> BuildInterchangeViewModel(Guid truckEntryId)
          {
              var truckEntry = await _db.TmsTruckEntries
                  .Include(t => t.TmsTruckRegister)
                  .Include(t => t.TmsDriverRegistration)
                  .FirstOrDefaultAsync(t => t.Id == truckEntryId);

              var assignedContainers = await _db.TmsContainerAssignments
                  .Include(a => a.AddedBy)
                  .Where(a => a.TmsTruckEntryId == truckEntryId)
                  .ToListAsync();


              // Get interchange info if exists
              var interchange = await _db.ExitTrucks
                  .FirstOrDefaultAsync(e => e.TruckEntryId ==truckEntryId);

              // Get container details from Conbis
              var containerDetails = await GetContainerDetails(assignedContainers);

              return new TmsInterchangeViewModel
              {
                  TruckId = truckEntryId,
                  TruckNo = truckEntry.TmsTruckRegister?.TruckNo,
                  DriverName = $"{truckEntry.TmsDriverRegistration?.FirstName} {truckEntry.TmsDriverRegistration?.LastName}",
                  DriverLicense = truckEntry.TmsDriverRegistration?.LicenseNo,
                  EntryDate = truckEntry.DateArrival,
                  AxelType = truckEntry.TmsTruckRegister.AxleType,
                  //LoadingType = truckEntry,
                  InterchangeNo = interchange?.InterchangeNo,
                  AssignedContainers = assignedContainers.Select(a => new ContainerAssignmentDto
                  {
                      ContainerNo = a.containerNo,
                      Size = a.ContainerSize,
                      LoadingStatus = a.ContainerLoadingSatus,
                      DateLoaded = a.DateAdded,
                      AddedBy = a.AddedBy?.FirstName
                  }).ToList(),
                  ContainerConditions = ContainerCondition.Select(c => new ContainerConditionDto
                  {
                      ContainerNo = c.ContainerAssignment?.containerNo,
                      Condition = _db.conditionalTypes
                          .FirstOrDefault(ct => ct.conditionTypeID == c.conditionTypeID)?.conditionType,
                      DamagePart = c.damagePart,
                      DateAdded = c.DateAdded,
                      AddedBy = c.AddedBy?.FirstName
                  }).ToList(),
                  BLNumbers = containerDetails.BLNumbers,
                  DONumbers = containerDetails.DONumbers,
                  GoodsDescriptions = containerDetails.GoodsDescriptions,
                  AgencyNames = containerDetails.AgencyNames
              };


          }
          */

        private async Task<TmsInterchangeViewModel> BuildInterchangeViewModel(Guid truckEntryId)
        {
            // Load truck entry
            var truckEntry = await _db.TmsTruckEntries
                .Include(t => t.TmsTruckRegister)
                .Include(t => t.TmsDriverRegistration)
                .FirstOrDefaultAsync(t => t.Id == truckEntryId);

            if (truckEntry == null)
                return null;

            // Assigned containers for this truck
            var assignedContainers = await _db.TmsContainerAssignments
                .Include(a => a.AddedBy)
                .Where(a => a.TmsTruckEntryId == truckEntryId && !a.IsDeleted)
                .ToListAsync();

            // Get existing interchange (if any)
            var interchange = await _db.TmsInterchanges
                .FirstOrDefaultAsync(e => e.TmsTruckEntryId == truckEntryId && !e.IsDeleted);

            // Get container assignment IDs
            var assignmentIds = assignedContainers.Select(a => a.Id).ToList();

            // Get related container conditions
            var conditions = await _db.TmsContainerConditions
                .Include(c => c.AddedBy)
                .Include(c => c.ConditionTypes)
                .Include(c => c.TmsContainerAssignment)
                .Where(c => assignmentIds.Contains(c.TmsContainerAssignmentId) && c.IsDeleted == false)
                .ToListAsync();

            // Get external container details from Conbis
            ContainerDetailsDto containerDetails;

            if (interchange != null)
            {
                containerDetails = new ContainerDetailsDto
                {
                    BLNumbers = new List<string> { interchange.BLNo },
                    DONumbers = new List<string> { interchange.DONo },
                    GoodsDescriptions = new List<string> { interchange.GoodDescription },
                    AgencyNames = new List<string> { interchange.Agency }
                };
            }
            else
            {
                try
                {
                    containerDetails = await GetContainerDetails(assignedContainers);
                }
                catch (Exception)
                {
                    containerDetails = new ContainerDetailsDto
                    {
                        BLNumbers = new List<string> { "N/A" },
                        DONumbers = new List<string> { "N/A" },
                        GoodsDescriptions = new List<string> { "N/A" },
                        AgencyNames = new List<string> { "N/A" }
                    };
                }


            }

            // Build and return the view model
            return new TmsInterchangeViewModel
            {
                TruckId = truckEntry.Id,
                TruckNo = truckEntry.TmsTruckRegister?.TruckNo ?? "N/A",
                DriverName =
                    $"{truckEntry.TmsDriverRegistration?.FirstName ?? "N/A"} {truckEntry.TmsDriverRegistration?.LastName ?? ""}"
                        .Trim(),
                DriverLicense = truckEntry.TmsDriverRegistration?.LicenseNo ?? "N/A",
                EntryDate = truckEntry.DateArrival,
                AxelType = truckEntry.TmsTruckRegister?.AxleType ?? 0,
                InterchangeNo = interchange?.InterchangeNo,

                AssignedContainers = assignedContainers.Select(a => new ContainerAssignmentDto
                {
                    ContainerNo = a.containerNo ?? "N/A",
                    Size = a.ContainerSize,
                    LoadingStatus = a.ContainerLoadingSatus ?? "N/A",
                    DateLoaded = a.DateAdded,
                    SerialNo = a.SealNumber,
                    AddedBy = a.AddedBy?.FirstName ?? "N/A"
                }).ToList(),

                ContainerConditions = conditions.Select(c => new ContainerConditionDto
                {
                    ContainerNo = c.TmsContainerAssignment?.containerNo ?? "N/A",
                    Condition = c.ConditionTypes?.conditionType ?? "N/A",
                    DamagePart = c.damagePart ?? "N/A",
                    DateAdded = c.DateAdded,
                    AddedBy = c.AddedBy?.FirstName ?? "N/A"
                }).ToList(),

                BLNumbers = containerDetails?.BLNumbers?.Any() == true
                    ? containerDetails.BLNumbers
                    : new List<string> { "N/A" },
                DONumbers = containerDetails?.DONumbers?.Any() == true
                    ? containerDetails.DONumbers
                    : new List<string> { "N/A" },
                GoodsDescriptions = containerDetails?.GoodsDescriptions?.Any() == true
                    ? containerDetails.GoodsDescriptions
                    : new List<string> { "N/A" },
                AgencyNames = containerDetails?.AgencyNames?.Any() == true
                    ? containerDetails.AgencyNames
                    : new List<string> { "N/A" },
                VesselName = containerDetails?.VesselName?.Any() == true
                ? containerDetails.VesselName
                : new List<string> { "N/A" },
                ShippingLine = containerDetails?.ShippingLine?.Any() == true
                    ? containerDetails.ShippingLine
                    : new List<string> { "N/A" },
                VesselArrivalDate = containerDetails?.VesselArrivalDate,
                VoyageNumber = containerDetails?.VoyageNumber?.Any() == true
                    ? containerDetails.VoyageNumber
                    : new List<string> { "N/A" },
                VoyageRotation = containerDetails?.VoyageRotation?.Any() == true
                    ? containerDetails.VoyageRotation : new List<string> { "N/A" },
                   
                
            };

            /* return new TmsInterchangeViewModel
             {
                 TruckId = truckEntry.Id,
                 TruckNo = truckEntry.TmsTruckRegister?.TruckNo,
                 DriverName = $"{truckEntry.TmsDriverRegistration?.FirstName} {truckEntry.TmsDriverRegistration?.LastName}",
                 DriverLicense = truckEntry.TmsDriverRegistration?.LicenseNo,
                 EntryDate = truckEntry.DateArrival,
                 AxelType = truckEntry.TmsTruckRegister?.AxleType ?? 0,
                 InterchangeNo = interchange?.InterchangeNo,
                 AssignedContainers = assignedContainers.Select(a => new ContainerAssignmentDto
                 {
                     ContainerNo = a.containerNo,
                     Size = a.ContainerSize,
                     LoadingStatus = a.ContainerLoadingSatus,
                     DateLoaded = a.DateAdded,
                     AddedBy = a.AddedBy?.FirstName
                 }).ToList(),
                 ContainerConditions = conditions.Select(c => new ContainerConditionDto
                 {
                     ContainerNo = c.TmsContainerAssignment?.containerNo,
                     Condition = c.ConditionTypes?.conditionType,
                     DamagePart = c.damagePart,
                     DateAdded = c.DateAdded,
                     AddedBy = c.AddedBy?.FirstName
                 }).ToList(),
                 BLNumbers = containerDetails.BLNumbers,
                 DONumbers = containerDetails.DONumbers,
                 GoodsDescriptions = containerDetails.GoodsDescriptions,
                 AgencyNames = containerDetails.AgencyNames
             };*/
        }


        private async Task<ContainerDetailsDto> GetContainerDetails(List<TmsContainerAssignment> assignments)
        {
            var result = new ContainerDetailsDto();


            if (!assignments.Any()) return result;
            try
            {
                // Try a simple connection check
                await _cdb.Database.OpenConnectionAsync();
                _cdb.Database.CloseConnection();
            }
            catch
            {
                // If connection fails, return default values like "N/A"
                result.BLNumbers.Add("N/A");
                result.DONumbers.Add("N/A");
                result.GoodsDescriptions.Add("N/A");
                result.AgencyNames.Add("N/A");
                result.VesselName.Add("N/A");
                result.ShippingLine.Add("N/A");
               // result.VesselArrivalDate.Add("N/A");
                result.VoyageRotation.Add("N/A");
                result.VoyageNumber.Add("N/A");
                
                return result;
            }

            try
            {
                
                var VesselNames= assignments.Select(a=>a.vesselName).Distinct()
                    .ToList();
                if (VesselNames.Count > 0)
                    result.VesselName.AddRange(VesselNames);
                else
                    result.VesselName.Add("N/A");
                
                var VesselArrivalDates= assignments.Select(a=>a.VesselArrivalDate).Distinct()
                    .ToList();

                if (VesselArrivalDates.Count > 0)
                    result.VesselArrivalDate.AddRange(VesselArrivalDates);
                //else
                  //  result.VesselArrivalDate.Add("N/A");
                
                var VoyageRotations= assignments.Select(a=>a.VoyageRotation).Distinct()
                    .ToList();
                if (VoyageRotations.Count > 0)
                    result.VoyageRotation.AddRange(VoyageRotations);
                else
                    result.VoyageRotation.Add("N/A");
                
                var VoyageNumbers= assignments.Select(a=>a.voyageNumber).Distinct()
                    .ToList();
                if (VoyageNumbers.Count > 0)
                    result.VoyageNumber.AddRange(VoyageNumbers);
                else
                    result.VoyageNumber.Add("N/A");
               
                var doIds = assignments
                    .Select(a => a.DeliveryOrderId)
                    .Distinct()
                    .ToList();

                if (!doIds.Any()) return result;
                
                var shippingLineIds = assignments
                    .Select(a => a.ShippingLineId)
                    .Distinct()
                    .ToList();
                
               
                
               // if (!shippinglineIds.Any()) return result;

                // Step 1: Load delivery orders and Shipping Line from MySQL (Conbis)
                var deliveryOrders = await _cdb.TmsDeliveryOrders
                    .Where(i => doIds.Contains((int)i.DeliveryOrderId))
                    .ToListAsync();

                
                
                var shippingLines = new List<TmsShippingLines>();
                if (shippingLineIds.Count > 0)
                {
                    shippingLines = await _cdb.TmsShippingLines
                        .Where(sl => shippingLineIds.Contains((int)sl.LineId))
                        .ToListAsync();
                }
                
                var shipNameById = shippingLines
                    .GroupBy(sl => (int)sl.LineId)
                    .ToDictionary(
                        g => g.Key,
                        g => {
                            var ship = g.FirstOrDefault();
                            var name = ship != null ? (ship.LineName) : null;
                            return string.IsNullOrWhiteSpace(name) ? "N/A" : name;
                        }
                    );
                
                // DO -> distinct shipping line names (via assignments) 
                
                var doIdToShipNames = assignments
                    .Where(a => a.DeliveryOrderId != null)
                    .GroupBy(a => (int)a.DeliveryOrderId)
                    .ToDictionary(
                        g => g.Key,
                        g =>
                        {
                            var names = g.Select(a => a.ShippingLineId)
                                .Where(id => id != null && shipNameById.ContainsKey((int)id))
                                .Select(id => shipNameById[(int)id])
                                .Distinct()
                                .ToList();
                            return names;
                        }
                    );

                // Step 2: Get Clearing Agent IDs
                var agentIds = deliveryOrders
                    .Where(d => d.ClearingAgentId != null)
                    .Select(d => d.ClearingAgentId)
                    .Distinct()
                    .ToList();

                // Step 3: Load agents
                var clearingAgents = await _cdb.TmsClearingAgents
                    .Where(ca => agentIds.Contains((int)ca.ClearingAgentId))
                    .ToListAsync();

                // Step 4: Build results
                foreach (var doInfo in deliveryOrders)
                {
                    result.BLNumbers.Add(doInfo.BlNumber ?? "N/A");
                    result.DONumbers.Add(doInfo.DeliveryOrderNumber ?? "N/A");
                    result.GoodsDescriptions.Add(doInfo.GoodsDescription ?? "N/A");
                   // result.VesselName.Add(doInfo.VesselName ?? "N/A");
                    
                    
                    var doKey = (int)doInfo.DeliveryOrderId;
                    List<string> shipNames;
                    if (doIdToShipNames.TryGetValue(doKey, out shipNames) && shipNames.Count > 0)
                        result.ShippingLine.Add(string.Join(", ", shipNames));
                    else
                        result.ShippingLine.Add("N/A");
                   

                    if (doInfo.ClearingAgentId.IsNumeric())
                    {
                        var agent = clearingAgents.FirstOrDefault(a => a.ClearingAgentId == doInfo.ClearingAgentId);
                        if (agent != null)
                        {
                            result.AgencyNames.Add(
                                $"{agent.ClearingAgentName ?? "N/A"} ({agent.ClearingAgentCode ?? "N/A"})");
                        }
                        else
                        {
                            result.AgencyNames.Add("N/A");
                        }
                    }
                    else
                    {
                        result.AgencyNames.Add("N/A");
                    }
                }
            }
            catch (Exception e)
            {
                // Fallback: return "N/A" for each field to prevent null issues
                result.BLNumbers.Add("N/A");
                result.DONumbers.Add("N/A");
                result.GoodsDescriptions.Add("N/A");
                result.AgencyNames.Add("N/A");
                result.VesselName.Add("N/A");
                result.ShippingLine.Add("N/A");
               // result.VesselArrivalDate.Add("N/A");
                result.VoyageRotation.Add("N/A");
                result.VoyageNumber.Add("N/A");
            }

            return result;
        }

        // [HttpGet]
        
        [Authorize(Policy = "TruckInterchangePolicy")]
        public IActionResult GetInterchangeForm(Guid truckId)
        {
            var model = new TmsAddInterchangeModel
            {
                TruckId = truckId
            };
            return PartialView("_InterchangeFormPartial", model);
        }

        [Authorize(Policy = "TruckInterchangePolicy")]
        [HttpPost]
        public async Task<IActionResult> AddInterchangeForm([FromForm] PrepareInterchangeViewModel model)
        {

            ViewBag.TruckEntryId = model.TruckId;
            ViewBag.BL = model.BLNumbers;
            ViewBag.DO = model.DONumbers;
            ViewBag.Agency = model.AgencyNames;
            ViewBag.Goods = model.GoodsDescriptions;
            ViewBag.VesselName = model.VesselNames;
            ViewBag.ShippingLine = model.ShippingLines;

            var getTruckNo = await _db.TmsTruckEntries.Where(i => i.Id == model.TruckId)
                .Include(i => i.TmsTruckRegister).FirstOrDefaultAsync();

            ViewBag.TruckNo = getTruckNo.TmsTruckRegister.TruckNo;
            ViewBag.Countries = await _db.Country.ToListAsync();
            ViewBag.Terminal = await _db.Units.Where(i => i.UnitName.Contains("Terminal")).ToListAsync();

            return View("AddInterchange");
        }

        [HttpPost]
        public IActionResult PrepareInterchange(Guid truckId, string doNos, string blNos, string agencyNames,
            string goods)
        {

            return RedirectToAction("AddInterchange", new { truckId });
        }


        [Authorize(Policy = "TruckInterchangePolicy")]
        [HttpPost]
        public async Task<IActionResult> AddInterchange(TmsInterchange model)
        {
            
            if (model.TransferType == "Direct" && ModelState.ContainsKey("Destination"))
            {
                ModelState["Destination"].Errors.Clear();
                ModelState["Destination"].ValidationState = ModelValidationState.Valid;
            }
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid form submission.";
                ViewBag.Truck = model.TmsTruckEntryId;
               // return View("Interchange");
               return RedirectToAction("InterchangeFromCondition", new { Guid = model.TmsTruckEntryId });
            }

            var truckEntry = await _db.TmsTruckEntries.FirstOrDefaultAsync(i => i.Id == model.TmsTruckEntryId);
            if (truckEntry == null)
            {
                TempData["ErrorMessage"] = "Truck entry not found.";
                //return View("Interchange");
                return RedirectToAction("InterchangeFromCondition", new { Guid = model.TmsTruckEntryId });
            }
            
            //check if Interchnage Exists
            
            var checkInterchange = await _db.TmsInterchanges.Where(i=>i.TmsTruckEntryId==model.TmsTruckEntryId && i.IsDeleted==false).AnyAsync();
            if (checkInterchange)
            {
                TempData["ErrorMessage"] = "Truck Already Has Interchange.";
                return RedirectToAction("InterchangeFromCondition", new { Guid = model.TmsTruckEntryId });
            }
            
            

            // Check if truck already exited
            var exitExists = await _db.TmsExitTrucks
                .AnyAsync(i =>
                    i.DateAdded != null && i.TmsTruckEntryId == model.TmsTruckEntryId &&
                    i.InterchangeNo == model.InterchangeNo);

            if (exitExists)
            {
                TempData["ErrorMessage"] = "Truck Already Exited.";
                return RedirectToAction("InterchangeFromCondition", new { Guid = model.TmsTruckEntryId });
            }


            // Check if interchange number already used
            var interchangeExists = await _db.TmsInterchanges
                .AnyAsync(i => i.InterchangeNo == model.InterchangeNo);

            if (interchangeExists)
            {
                TempData["ErrorMessage"] = "Interchange Number has been assigned to a different Truck.";
                //return View("Interchange");
                return RedirectToAction("InterchangeFromCondition", new { Guid = model.TmsTruckEntryId });
            }

            // Generate Interchange No
            string newInterchangeNo = await _dataHelper.GenerateTmsInterchange(model.TmsTruckEntryId);



            // Create Interchange entry
            var interchange = new TmsInterchange
            {
                TmsTruckEntryId = model.TmsTruckEntryId,
                FinalDate = model.FinalDate,
                BLNo = model.BLNo,
                DONo = model.DONo,
                DriverNo = model.DriverNo,
                Destination = model.Destination,
                InterchangeNo = newInterchangeNo,
                GoodDescription = model.GoodDescription,
                TruckBackNo = model.TruckBackNo,
                Agency = model.Agency,
                AgentName = model.AgentName,
                AgentPhoneNo = model.AgentPhoneNo,
                AgentId = model.AgentPhoneNo,
                SealNumber = model.SealNumber,
                ShippingLineReferenceNo = model.ShippingLineReferenceNo,
                AddedBy = _dataHelper.GetLoggedInuser(),
                VesselName = model.VesselName,
                ShippingLine = model.ShippingLine,
            };

            // Save to DB
            await _db.TmsInterchanges.AddAsync(interchange);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Truck Interchange Added successfully";
           /* return Json(new
            {
                success = true,
                redirectUrl = Url.Action("InterchangeFromCondition", new
                {
                    TruckEntryId = model.TmsTruckEntryId
                })
            });*/
                
            return RedirectToAction("InterchangeFromCondition", new { TruckEntryId = model.TmsTruckEntryId });
        }



        //Container Condition
        public async Task<IActionResult> ContainerCondition(Guid TruckEntryId)
        {
            ViewBag.TruckEntryId = TruckEntryId;
            ViewBag.Containers = await _db.TmsContainerAssignments
                .Where(c => c.TmsTruckEntryId == TruckEntryId)
                .ToListAsync();
            ViewBag.Conditions = await _db.conditionalTypes
                .Where(c => c.IsDeleted == false)
                .ToListAsync();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubmitContainerCondition([FromBody] TmsContainerConditionSubmissionViewModel submission)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid data submitted"
                    });
                }

                var userId = _dataHelper.GetLoggedInuser();
                var now = DateTime.UtcNow;

                foreach (var item in submission.ContainerData)
                {
                    if (!await _db.TmsContainerConditions.AnyAsync(c =>
                            c.TmsContainerAssignmentId == item.TmsContainerAssignmentId &&
                            c.conditionTypeID == item.conditionTypeID &&
                            c.damagePart == item.damagePart))
                    {
                        _db.TmsContainerConditions.Add(new TmsContainerCondition
                        {
                            TmsContainerAssignmentId = item.TmsContainerAssignmentId,
                            conditionTypeID = item.conditionTypeID,
                            damagePart = item.damagePart,
                            DamageDescription = item.DamageDescription,
                            Severity = item.Severity,
                            AddedBy = userId,
                            DateAdded = now,
                            IsDeleted = false
                        });
                    }
                }

                await _db.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    redirectUrl = Url.Action("InterchangeFromCondition", new
                    {
                        TruckEntryId = submission.TruckId
                    })
                });
            }
            catch (Exception ex)
            {
                // Log the exception
                return Json(new
                {
                    success = false,
                    message = "An error occurred while saving conditions"
                });
            }
        }

        public IActionResult InterchangeFromCondition(Guid TruckEntryId)
        {
            //  var truck = _db.tmsTruckEntries.Where(c => c.id == TruckEntryId).Include(i=>i.tmsr).FirstOrDefault();

            // _db.TmsTruckRegisters.FirstOrDefault(t => t.Id == truckId);

            var truckNo = _db.TmsTruckEntries.Where(i => i.Id == TruckEntryId).Include(i => i.TmsTruckRegister)
                .Select(i => i.TmsTruckRegister.TruckNo).FirstOrDefault();


            if (truckNo == null)
            {
                return RedirectToAction("Interchange"); // fallback
            }

            var searchModel = new TmsInterchangeSearchModel
            {
                TruckNo = truckNo
            };

            return RedirectToAction("SearchTruckInterchangeFromCondition", searchModel);
        }
        
        
        //Add Container Serial No
        public async Task<IActionResult> ContainerSerialNo(Guid TruckEntryId)
        {
            ViewBag.TruckEntryId = TruckEntryId;
            ViewBag.Containers = await _db.TmsContainerAssignments
                .Where(c => c.TmsTruckEntryId == TruckEntryId)
                .ToListAsync();
            ViewBag.Conditions = await _db.conditionalTypes
                .Where(c => c.IsDeleted == false)
                .ToListAsync();

            return View();
        }
        
        
           [HttpPost]
        public async Task<IActionResult> SubmitContainerSerialNo([FromBody] TmsContainerSerialNoSubmissionViewModel submission)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid data submitted"
                    });
                }

                var userId = _dataHelper.GetLoggedInuser();
                var now = DateTime.UtcNow;

                foreach (var item in submission.ContainerData)
                {
                    if (await _db.TmsContainerAssignments.AnyAsync(c =>
                            c.Id == item.TmsContainerAssignmentId))
                    {
                        var getContainer = await _db.TmsContainerAssignments.FirstOrDefaultAsync(c =>
                            c.Id == item.TmsContainerAssignmentId);

                        if (getContainer != null)
                        {
                            getContainer.SealNumber = item.TmsContainerSerialNo;
                        }
                    }
                }

                await _db.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    redirectUrl = Url.Action("InterchangeFromCondition", new
                    {
                        TruckEntryId = submission.TruckId
                    })
                });
            }
            catch (Exception ex)
            {
                // Log the exception
                return Json(new
                {
                    success = false,
                    message = "An error occurred while saving serial numbers"
                });
            }
        }


        
        #region Printing
        public async Task<IActionResult> PrintInterchange12(string Id)
        {

            //  var dataString = "Name: Abraham, Age: 20";

            try
            {
                ViewData["interchnageNo"] = Id;
                string jsonData = "{\"InterchangeNo\": \"" + Id + "\"}";

                string containers = "";

                var getInterchange = await _db.TmsInterchanges.Where(i => i.InterchangeNo == Id && i.IsDeleted != true)
                    .Include(i => i.TmsTruckEntry).Include(i => i.TmsTruckEntry.Unit)
                    .Include(i => i.TmsTruckEntry.TmsTruckRegister)
                    .Include(i => i.TmsTruckEntry.TmsDriverRegistration).FirstOrDefaultAsync();
                var getContainers = await _db.TmsContainerAssignments
                    .Where(i => i.TmsTruckEntryId == getInterchange.TmsTruckEntryId).ToListAsync();

                if (getContainers.Count > 0)
                {
                    foreach (var c in getContainers)
                    {
                        containers += ", " + c.containerNo;
                    }
                }

                string baseUrl = "https://opsservice.ghanaports.net/Truck/"; // Base URL of your application
                string printInterchangeUrl = $"{baseUrl}TmsExitTruck/PrintInterchange/{Id}"; // Constructed URL

                string printInterchangeLink = $"<a href='{printInterchangeUrl}' target='_blank'>View Interchange</a>";



                string jsonData2 = "{" +
                                   $"\"View Interchange Link\": \"{printInterchangeLink}\"," +
                                   $"\"Truck No\": \"{getInterchange?.TmsTruckEntry?.TmsTruckRegister?.TruckNo ?? "N/A"}\"," +
                                   $"\"Driver Name\": \"{getInterchange?.TmsTruckEntry?.TmsDriverRegistration?.FirstName ?? "N/A"} " +
                                   $"({getInterchange?.TmsTruckEntry?.TmsDriverRegistration?.LicenseNo ?? "N/A"})\"," +
                                   $"\"Driver PhoneNo\": \"{getInterchange?.DriverNo ?? "N/A"}\"," +
                                   $"\"Entry date\": \"{getInterchange?.TmsTruckEntry?.DateArrival.ToShortDateString() ?? "N/A"}\"," +
                                   $"\"Exit Date\": \"{getInterchange?.FinalDate?.ToShortDateString() ?? "N/A"}\"," +
                                   $"\"From\": \"{getInterchange?.TmsTruckEntry?.Unit?.UnitName ?? "N/A"}\"," +
                                   $"\"Truck Destination\": \"{getInterchange?.Destination ?? "N/A"}\"," +
                                   $"\"InterchangeNo\": \"{Id}\"," +
                                   $"\"Containers\": \"{containers}\"," +
                                   $"\"Agency\": \"{getInterchange?.Agency ?? "N/A"}\"," +
                                   $"\"Date Created\": \"{getInterchange?.DateAdded.ToShortDateString() ?? "N/A"}\"" +
                                   "}";

                var getContainerInfo = await _db.TmsContainerAssignments
                    .Where(i => i.TmsTruckEntryId == getInterchange.TmsTruckEntryId)
                    .ToListAsync();


                Barcode barcode = new Barcode();
                /* barcode.Encode(TYPE.CODE39Extended, jsonData, Color.Black, Color.White,  1000, 250);
                 Image img = barcode.EncodedImage;
                 var data = ConvertImageToBytes(img);
                  // Pass the image data to the view using ViewData
                  ViewData["ImageData"] = Convert.ToBase64String(data); // Convert the byte array to a base64 string
  */
                // barcode.IncludeLabel = true; // Include the human-readable label
                Image img = barcode.Encode(BarcodeLib.TYPE.CODE128, jsonData, Color.Black, Color.White, 600, 100);
                //  Image img1 = barcode.Encode(BarcodeLib.TYPE., jsonData, Color.Black, Color.White, 600, 100);

                QRCodeGenerator generator = new QRCodeGenerator();
                QRCodeData qrCodeData = generator.CreateQrCode(jsonData2, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap bitmap = qrCode.GetGraphic(15);

                //convert QRCode image to pass to View
                var bitmapBytes = ConvertImageToBytes(bitmap);
                ViewData["ImageQRCode"] = Convert.ToBase64String(bitmapBytes);

                // Convert the barcode image to bytes and pass it to the view
                var data = ConvertImageToBytes(img);
                ViewData["ImageData"] = Convert.ToBase64String(data);

                var location = "";

                if (getInterchange.TmsTruckEntry.Unit.UnitName.Contains("Devanning"))
                {
                    location = "Transit Terminal";
                }
                else
                {
                    location = getInterchange.TmsTruckEntry.Unit.UnitName;
                }

                //ViewBag.Terminal = getInterchange.TmsTruckEntry.Unit.UnitName;
                ViewBag.Terminal = location;


            }
            catch (Exception e)
            {
                TempData["ErrorMessage"] = "Error: " + e.Message;

            }

            /* // Generate barcode using BarcodeLib
             Barcode barcode = new Barcode();
             System.Drawing.Image img = barcode.Encode(TYPE.CODE39, dataString, Color.Black, Color.White, 250, 100);
             // Convert System.Drawing.Image to ImageSharp Image
              var memoryStream = new MemoryStream();
             img.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Png);
             memoryStream.Seek(0, SeekOrigin.Begin);
             Image<Rgba32> imageSharp = Image.Load<Rgba32>(memoryStream);

             // You can now use ImageSharp to process this image
             // For example, resizing (optional)
             imageSharp.Mutate(x => x.Resize(250, 100));

             // Convert ImageSharp Image to Base64 for web display
              var finalStream = new MemoryStream();
             imageSharp.Save(finalStream, new PngEncoder());
             finalStream.Seek(0, SeekOrigin.Begin);
             string base64Image = Convert.ToBase64String(finalStream.ToArray());

             // Prepare the model for the view
             BarcodeReader barcodeReader = new BarcodeReader
             {
                 BarcodeImage = "data:image/png;base64," + base64Image
             };*/



            return View("PrintInterchange");
        }

        private byte[] ConvertImageToBytes(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public async Task<IActionResult> PrintInterchange(string Id)
        {
            if (string.IsNullOrEmpty(Id))
            {
                TempData["ErrorMessage"] = "Interchange ID cannot be empty";
                return RedirectToAction("Index");
            }

            try
            {
                ViewData["interchnageNo"] = Id;

                // Get interchange data with related entities
                var getInterchange = await _db.TmsInterchanges
                    .Where(i => i.InterchangeNo == Id && !i.IsDeleted)
                    .Include(i => i.TmsTruckEntry)
                    .ThenInclude(e => e.Unit)
                    .Include(i => i.TmsTruckEntry)
                    .ThenInclude(e => e.TmsTruckRegister)
                    .Include(i => i.TmsTruckEntry)
                    .ThenInclude(e => e.TmsDriverRegistration)
                    .FirstOrDefaultAsync();

                if (getInterchange == null)
                {
                    TempData["ErrorMessage"] = $"Interchange with ID {Id} not found";
                    return RedirectToAction("Index");
                }

                // Get container information
                var getContainers = await _db.TmsContainerAssignments
                    .Where(i => i.TmsTruckEntryId == getInterchange.TmsTruckEntryId)
                    .ToListAsync();

                string containers = string.Join(", ", getContainers.Select(c => c.containerNo));
                
                //GET CONDITION
                var getContainerCondition = await _db.TmsContainerConditions.Where(i => i.TmsContainerAssignment.TmsTruckEntryId == getInterchange.TmsTruckEntryId).Include(i=>i.ConditionTypes)
                    .Include(i => i.TmsContainerAssignment).Include(i => i.AddedBy).ToListAsync();


                // Generate data for barcode and QR code
                string jsonData = Newtonsoft.Json.JsonConvert.SerializeObject(new { InterchangeNo = Id });

                string baseUrl = $"{Request.Scheme}://{Request.Host}";
                string printInterchangeUrl = $"{baseUrl}/TmsExitTruck/PrintInterchange/{Id}";
                
                var containerConditions = getContainerCondition.Select(cc => new 
                {
                    ContainerNo = cc.TmsContainerAssignment?.containerNo ?? "N/A",
                    ConditionType = cc.ConditionTypes.conditionType ?? "N/A",
                    Part = cc.damagePart ?? "N/A",
                }).ToList();


                var CodeData = new
                {
                    InterchangeLink = printInterchangeUrl,
                    TruckNo = getInterchange.TmsTruckEntry?.TmsTruckRegister?.TruckNo ?? "N/A",
                    DriverName =
                        $"{getInterchange.TmsTruckEntry?.TmsDriverRegistration?.FirstName ?? "N/A"} {getInterchange.TmsTruckEntry?.TmsDriverRegistration?.LastName ?? ""}",
                    LicenseNo = getInterchange.TmsTruckEntry?.TmsDriverRegistration?.LicenseNo ?? "N/A",
                    DriverPhone = getInterchange.DriverNo ?? "N/A",
                    EntryDate = getInterchange.TmsTruckEntry?.DateArrival.ToString("yyyy-MM-dd") ?? "N/A",
                    ExitDate = getInterchange.FinalDate?.ToString("yyyy-MM-dd") ?? "N/A",
                    FromLocation = getInterchange.TmsTruckEntry?.Unit?.UnitName ?? "N/A",
                    Destination = getInterchange.Destination ?? "N/A",
                    Containers = containers,
                    ContainerConditions = containerConditions,
                    Agency = getInterchange.Agency ?? "N/A",
                    CreatedDate = getInterchange.DateAdded.ToString("yyyy-MM-dd")
                };

                string jsonData2 = Newtonsoft.Json.JsonConvert.SerializeObject(CodeData);

                // Generate barcode
                var barcode = new Barcode();
                var barcodeImage =
                    barcode.Encode(BarcodeLib.TYPE.CODE128, jsonData, Color.Black, Color.White, 600, 100);
                ViewData["ImageData"] = ConvertToBase64(barcodeImage);

                // Generate QR code
                var qrGenerator = new QRCodeGenerator();
                var qrCodeData = qrGenerator.CreateQrCode(jsonData2, QRCodeGenerator.ECCLevel.Q);
                var qrCode = new QRCode(qrCodeData);
                var qrCodeImage = qrCode.GetGraphic(15);
                ViewData["ImageQRCode"] = ConvertToBase64(qrCodeImage);

                // Determine location
                var location =
                    getInterchange.TmsTruckEntry.Unit.UnitName.IndexOf("Devanning",
                        StringComparison.OrdinalIgnoreCase) >= 0
                        ? "Transit Terminal"
                        : getInterchange.TmsTruckEntry.Unit.UnitName;

                ViewBag.Terminal = location;

                return View("PrintInterchange");
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error printing interchange {Id}: {ex}");
                TempData["ErrorMessage"] = $"An error occurred while processing your request: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
        

        private string ConvertToBase64(Image image)
        {
            using (var ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return Convert.ToBase64String(ms.ToArray());
            }
        }


        #endregion


        #region Exit Truck From Terminal

          [Authorize(Policy = "AddTMSTruckGateOutPolicy")]
        public IActionResult ExitTruck()
        {
            try
            {
                var locationId = _dataHelper.getUserLocation();
                var isAdmin = _dataHelper.IsCurrentUserAdmin();

                var query = _db.TmsTruckEntries
                    .Include(t => t.TmsTruckRegister)
                    .Where(t => t.Status == EntryStatus.In_Terminal && t.IsDeleted == false);

                if (!isAdmin)
                {
                    query = query.Where(t => t.UnitId == locationId);
                }

                var availableTrucks = _db.TmsTruckEntries
                    .Include(t => t.TmsTruckRegister)
                    .Where(t => t.Status == EntryStatus.In_Terminal && t.IsDeleted == false)
                    .Where(t => isAdmin || t.UnitId == locationId)
                    .Select(t => new TruckViewModel
                    {
                        TruckNo = t.TmsTruckRegister.TruckNo,
                        TruckId = t.TmsTruckRegister.Id
                    })
                    .Distinct()
                    .ToList();

                ViewBag.AvailableTrucks = availableTrucks;

                return View(new TmsInterchangeViewModel());
            }
            catch (Exception ex)
            {
                // Log error
                return View(new TmsInterchangeViewModel { ErrorMessage = "Error loading available trucks" });
            }
        }

        [Authorize(Policy = "AddTMSTruckGateOutPolicy")]
        [HttpGet]
        public async Task<IActionResult> SearchTruckExit(TmsInterchangeSearchModel model)
        {
            var locationId = _dataHelper.getUserLocation();
            var isAdmin = _dataHelper.IsCurrentUserAdmin();
            var availableTrucks = _db.TmsTruckEntries
                .Include(t => t.TmsTruckRegister)
                .Where(t => t.Status == EntryStatus.In_Terminal && t.IsDeleted == false)
                .Where(t => isAdmin || t.UnitId == locationId)
                .Select(t => new TruckViewModel
                {
                    TruckNo = t.TmsTruckRegister.TruckNo,
                    TruckId = t.TmsTruckRegister.Id
                })
                .Distinct()
                .ToList();
            if (!ModelState.IsValid)
            {


                ViewBag.AvailableTrucks = availableTrucks;
                return View("Interchange", new TmsInterchangeViewModel { ErrorMessage = "Invalid truck number" });
            }

            try
            {
                //  var locationId = _dataHelper.getUserLocation();
                //var isAdmin = _dataHelper.IsCurrentUserAdmin();

                // Get truck information
                var truck = await _db.TmsTruckRegisters
                    .FirstOrDefaultAsync(t => t.TruckNo == model.TruckNo && !t.IsDeleted);

                if (truck == null)
                {
                    ViewBag.AvailableTrucks = availableTrucks;
                    return View("ExitTruck", new TmsInterchangeViewModel
                    {
                        ErrorMessage = $"{model.TruckNo} not found in the system"
                    });
                }

                // Get current truck entry
                var truckEntry = await _db.TmsTruckEntries
                    .Include(t => t.TmsTruckRegister)
                    .Include(t => t.TmsDriverRegistration)
                    .FirstOrDefaultAsync(t => t.TmsTruckRegisterId == truck.Id &&
                                              (t.Status == EntryStatus.In_Terminal) &&
                                              t.IsDeleted == false &&
                                              (isAdmin || t.UnitId == locationId));

                if (truckEntry == null)
                {
                    ViewBag.AvailableTrucks = availableTrucks;
                    return View("ExitTruck", new TmsInterchangeViewModel
                    {
                        ErrorMessage = $"{model.TruckNo} is not currently at the terminal"
                    });
                }

                var CurrentTerminal = await _db.Units.Where(i => i.UnitID == locationId).FirstOrDefaultAsync();

                ViewBag.AvailableTrucks = availableTrucks;
                ViewBag.Terminal = CurrentTerminal.UnitName;
                // Prepare view model
                var viewModel = await BuildInterchangeViewModel(truckEntry.Id);

                return View("ExitTruck", viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.AvailableTrucks = availableTrucks;
                // Log error
                return View("ExitTruck", new TmsInterchangeViewModel
                {
                    ErrorMessage = "An error occurred while processing your request"
                });
            }
        }


        [Authorize(Policy = "AddTMSTruckGateOutPolicy")]
        [HttpGet]
        public async Task<IActionResult> AddExit(Guid truckEntryId)
        {
            var truck = await _db.TmsTruckEntries
                .Include(t => t.TmsTruckRegister).FirstOrDefaultAsync(t => t.Id == truckEntryId);

            var getLocation = _dataHelper.getUserLocation();
            var currentLocation = await _db.Units.Where(i => i.UnitID == getLocation).Select(i => i.UnitName)
                .FirstOrDefaultAsync();
            var terminalOptions = _db.Units.Where(i => i.UnitID != getLocation).Select(u => new SelectListItem
                {
                    Value = u.UnitName.ToString(),
                    Text = u.UnitName
                })
                .ToList();

            var getInterchange = await _db.TmsInterchanges
                .FirstOrDefaultAsync(i => i.TmsTruckEntryId == truckEntryId && !i.IsDeleted);

            string InterchangeNo = "";

            if (getInterchange != null)
            {
                InterchangeNo = getInterchange.InterchangeNo;
            }

            if (truck == null)
            {
                TempData["ErrorMessage"] = "Truck entry not found.";
                return RedirectToAction("Index");
            }

            var exitStatus = await _db.TmsContainerAssignments
                .AnyAsync(i => i.TmsTruckEntryId == truckEntryId && i.IsDeleted == false)
                ? "Loaded"
                : "Empty";
            // Check if this is a special terminal (T3/MPS/3)
            var isTerminalT3 = currentLocation.Contains("T3") || currentLocation.Contains("MPS") ||
                               currentLocation.Contains("3");

            var interchangeNo = getInterchange?.InterchangeNo ?? "";
            var destination = getInterchange?.Destination;
            

            if (isTerminalT3)
            {
                var getInterchangedetails= await _db.TmsExitTrucks.Where(i=>i.TmsTruckEntryId==truckEntryId && i.IsDeleted == false).FirstOrDefaultAsync();
                interchangeNo = getInterchangedetails?.InterchangeNo ?? "";
                destination = getInterchangedetails?.DestinationTerminal??"";
            }

            var viewModel = new TmsExitTruckViewModel
            {
                TruckEntryId = truckEntryId,
                ExitDate = DateTime.UtcNow,
                InterchangeNo = interchangeNo,
                DestinationTerminal = destination,
                TerminalOptions = terminalOptions,
                ExitStatus = exitStatus,
                IsTerminalT3 = isTerminalT3,
                DestinationTerminalRequired = exitStatus == "Loaded" && isTerminalT3,

            };

            ViewBag.TruckNo = truck?.TmsTruckRegister?.TruckNo ?? "N/A";
            ViewBag.CurrentLocation = currentLocation; // Pass location to view
            ViewBag.ExitStatus = exitStatus;


            return View("AddExit", viewModel);
        }


        [Authorize(Policy = "AddTMSTruckGateOutPolicy")]
        [HttpPost]
        public async Task<IActionResult> SubmitExitTruck(TmsExitTruckViewModel model)
        {
            var getLocation = _dataHelper.getUserLocation();
            var currentLocation = await _db.Units.Where(i => i.UnitID != getLocation).Select(i => i.UnitName)
                .FirstOrDefaultAsync();

            // Validate destination terminal if required
            bool isTerminal3 = currentLocation.Contains("T3") || currentLocation.Contains("MPS");

            // Only validate destination for Terminal 3 with loaded containers
            if (isTerminal3 && model.ExitStatus == "Loaded")
            {
                if (string.IsNullOrEmpty(model.DestinationTerminal))
                {
                    ModelState.AddModelError("DestinationTerminal",
                        "Destination terminal is required for loaded containers in Terminal 3");
                }

                if (string.IsNullOrEmpty(model.InterchangeNo))
                {
                    ModelState.AddModelError("InterchangeNo",
                        "Interchange number is required for loaded containers in Terminal 3");
                }
            }

            if (!ModelState.IsValid)
            {
                // Repopulate terminal options if returning to view
                model.TerminalOptions = _db.Units
                    .Where(i => i.UnitID != getLocation)
                    .Select(u => new SelectListItem
                    {
                        Value = u.UnitID.ToString(),
                        Text = u.UnitName
                    })
                    .ToList();

                ViewBag.TruckNo = await _db.TmsTruckRegisters
                    .Where(t => t.Id == model.TruckEntryId)
                    .Select(t => t.TruckNo)
                    .FirstOrDefaultAsync();

                return View("ExitTruck");
            }

            var getTruckEntry = await _db.TmsTruckEntries.Where(i => i.Id == model.TruckEntryId).Include(i => i.Unit)
                .FirstOrDefaultAsync();

            var checkTruckExit = await _db.TmsExitTrucks
                .Where(i => i.TmsTruckEntryId == model.TruckEntryId && i.IsDeleted != false).FirstOrDefaultAsync();

            if (checkTruckExit != null)
            {
                // UPDATE EXISTING RECORD FOR TERMINAL 3
                if (isTerminal3)
                {
                    checkTruckExit.ExitStatus = model.ExitStatus;
                    checkTruckExit.DateExit = model.ExitDate;
                    checkTruckExit.AddedBy = _dataHelper.GetLoggedInuser();
                    checkTruckExit.DateAdded = DateTime.UtcNow;
                    checkTruckExit.Exited = true;

                    _db.TmsExitTrucks.Update(checkTruckExit);
                }
                else
                {
                    TempData["ErrorMessage"] = "Truck entry already exists.";
                    return RedirectToAction("ExitTruck");
                }

            }
            else
            {

               // DateTime exitDate = model.ExitDate;

                var exitTruck = new TmsExitTruck()
                {
                    TmsTruckEntryId = model.TruckEntryId,
                    DateExit = model.ExitDate,
                    ExitStatus = model.ExitStatus,
                    Exited = true, // Mark as exited
                    AddedBy = _dataHelper.GetLoggedInuser(),
                    DateAdded = DateTime.UtcNow,
                    InterchangeNo = model.InterchangeNo,
                    DestinationTerminal = model.DestinationTerminal,
                };
                _db.TmsExitTrucks.Add(exitTruck);
            }

            // Create initial GateIn activity
            var getActivity = await _db.TmsActivities.Where(i =>
                i.TmsTruckEntryId == model.TruckEntryId && i.ActivityType == ActivityType.ExitPortGate &&
                i.IsDeleted == false).FirstOrDefaultAsync();

            var CheckDestinationEntry = await _db.TmsActivities.AnyAsync(i =>
                i.TmsTruckEntryId == model.TruckEntryId && i.ActivityType == ActivityType.DestinationEntry);

            if (getActivity == null)
            {
                var activity = new TmsActivity
                {
                    TmsTruckEntryId = model.TruckEntryId,
                    ActivityType = CheckDestinationEntry ? ActivityType.DestinationExit : ActivityType.ExitPortGate,
                    UnitId = getTruckEntry.UnitId,
                    ActivityDateTime = model.ExitDate,
                    Status = ActivityStatus.Completed,
                    Notes = "Port gate exit",
                    DateAdded = DateTime.Now,
                    AddedBy = _dataHelper.GetLoggedInuser()
                };
                _db.TmsActivities.Add(activity);
            }


            getTruckEntry.Status = EntryStatus.Completed;


            await _db.SaveChangesAsync();

            TempData["Message"] = "Truck exit recorded successfully.";
            return RedirectToAction("ExitTruck");
        }

        #endregion


        #region Interchange

        public async Task<IActionResult> AllInterchange(string searchInterchangeNo, string searchTruckNo, int? unitId,
            int pageIndex = 1, int pageSize = 20)
        {
            // Get list of terminals for the filter dropdown
            ViewBag.Terminals = await _db.Units
                .OrderBy(u => u.UnitName)
                .Select(u => new SelectListItem
                {
                    Value = u.UnitID.ToString(),
                    Text = u.UnitName
                }).ToListAsync();

            // Base query
            var query = _db.TmsInterchanges
                .Where(i => !i.IsDeleted)
                .Include(i => i.TmsTruckEntry)
                .ThenInclude(te => te.Unit)
                .Include(i => i.TmsTruckEntry)
                .ThenInclude(te => te.TmsTruckRegister)
                .Include(i => i.TmsTruckEntry)
                .ThenInclude(te => te.TmsDriverRegistration)
                .Include(i => i.AddedBy).OrderByDescending(i=>i.DateAdded)
                .AsQueryable();

            // Filters
            if (!string.IsNullOrWhiteSpace(searchInterchangeNo))
                query = query.Where(i => i.InterchangeNo.Contains(searchInterchangeNo));

            if (!string.IsNullOrWhiteSpace(searchTruckNo))
                query = query.Where(i => i.TmsTruckEntry.TmsTruckRegister.TruckNo.Contains(searchTruckNo));

            if (unitId.HasValue)
                query = query.Where(i => i.TmsTruckEntry.Unit.UnitID == unitId.Value);

            // Sorting by Unit Name
            query = query.OrderBy(i => i.TmsTruckEntry.Unit.UnitName);

            // Projection
            var projectedQuery = query.Select(i => new InterchangeListViewModel
            {
                InterchangeNo = i.InterchangeNo,
                InterchangeID = i.Id,
                TruckNo = i.TmsTruckEntry.TmsTruckRegister.TruckNo,
                DriverName = i.TmsTruckEntry.TmsDriverRegistration.FirstName + " " +
                             i.TmsTruckEntry.TmsDriverRegistration.LastName,
                UnitName = i.TmsTruckEntry.Unit.UnitName,
                DateArrival = i.TmsTruckEntry.DateArrival,
                DateCreated = i.TmsTruckEntry.DateAdded,
                InterchangeNumber = i.InterchangeNo,
                /* LoadingType = i.TmsTruckEntry.LoadingType.ToString(),*/
                AddedBy = i.AddedBy.FirstName + " " + i.AddedBy.LastName,
                ExitStatus = _db.TmsExitTrucks.Any(et =>
                    et.InterchangeNo == i.InterchangeNo && et.DateExit != DateTime.MinValue)
                    ? "Exit"
                    : "Pending"
            });

            // Apply pagination
            var paginatedList =
                await ApplicationClass.PaginatedList<InterchangeListViewModel>.CreateAsync(projectedQuery, pageIndex,
                    pageSize);

            return View(paginatedList);
        }



        #endregion
    }

}


