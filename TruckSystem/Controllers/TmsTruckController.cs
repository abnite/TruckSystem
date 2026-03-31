using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml.FormulaParsing.Utilities;
using TruckSystem.ApplicationClass;
using TruckSystem.Conbis;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels;
using TruckSystem.ViewModels.TmsReportsViewModels;

namespace TruckSystem.Controllers
{
    [Authorize]
    public class TmsTruckController : Controller
    {
        private readonly TruckDbContext _context;
        private const int PageSize = 20; // Items per page
        private readonly DataHelper _dataHelper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ConbisproContext _cdb;

        public TmsTruckController(TruckDbContext context, DataHelper dataHelper,
            UserManager<ApplicationUser> userManager, ConbisproContext cdb)
        {
            _context = context;
            _dataHelper = dataHelper;
            _userManager = userManager;
            _cdb = cdb;
        }

        // GET
        public async Task<IActionResult> Index(string searchString, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;

            // Get current user and roles
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            var entriesQuery = _context.TmsTruckEntries
                .Where(i => i.IsDeleted == false && i.Status == EntryStatus.In_Terminal)
                .Include(e => e.TmsTruckRegister)
                .Include(e => e.TmsDriverRegistration)
                .Include(e => e.Unit)
                .OrderByDescending(e => e.DateArrival)
                .AsQueryable();

            if (!isAdmin)
            {
                entriesQuery = entriesQuery.Where(e => e.UnitId == user.Location);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                entriesQuery = entriesQuery.Where(e =>
                    e.TmsTruckRegister.TruckNo.Contains(searchString) ||
                    (e.TmsDriverRegistration != null &&
                     (e.TmsDriverRegistration.FirstName.Contains(searchString) ||
                      e.TmsDriverRegistration.LastName.Contains(searchString))) ||
                    e.Unit.UnitName.Contains(searchString) ||
                    e.InterchangeNo.Contains(searchString));
            }
            
            var projected = entriesQuery
                .Select(e => new TmsTruckEntryListVm
                {
                    Entry = e,
                    ContainerCount = _context.TmsContainerAssignments.Where(i=>i.IsDeleted==false)
                        .Count(a => a.TmsTruckEntryId == e.Id)
                });

          /*  var paginatedList = await ApplicationClass.PaginatedList<TmsTruckEntry>.CreateAsync(
                entriesQuery.AsNoTracking(),
                pageNumber ?? 1,
                PageSize);*/
            
            var paginatedList = await ApplicationClass.PaginatedList<TmsTruckEntryListVm>
                .CreateAsync(projected.AsNoTracking(), pageNumber ?? 1, PageSize);

            // Pass user role info to view
            ViewBag.IsAdmin = isAdmin;
            ViewBag.UserTerminal = user.Location;

            return View(paginatedList);
        }

        // GET: Create new entry
        [Authorize(Policy = "AddTMSTruckGateinPolicy")]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            ViewBag.IsAdmin = isAdmin;
            return View(new TmsTruckEntry
            {
                DateArrival = DateTime.Now
            });
        }

        // POST: Create new entry
        [Authorize(Policy = "AddTMSTruckGateinPolicy")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TmsTruckEntry entry)
        {

            if (ModelState.IsValid)
            {
                try
                {

                    var user = await _userManager.GetUserAsync(User);
                    var userTerminalId = user?.Location;
                    var today = DateTime.Today.Date;

                    // Check truck assignment status
                    var truckAssignment = await _context.TmsTruckDailyAssignments
                        .FirstOrDefaultAsync(a =>
                            a.TmsTruckRegisterId == entry.TmsTruckRegisterId && a.AssignmentDate.Date == today &&
                            a.Status == AssignmentStatus.Active);

                    if (!string.IsNullOrEmpty(entry.InterchangeNo))
                    {
                        // Validate interchange exists and truck is coming from another terminal
                        var exitRecord = await _context.TmsExitTrucks.Include(i => i.TmsTruckEntry)
                            .FirstOrDefaultAsync(i => i.InterchangeNo == entry.InterchangeNo);

                        if (exitRecord == null)
                        {
                            ModelState.AddModelError("InterchangeNo", "Invalid interchange number");
                            TempData["ErrorMessage"] = "Invalid interchange number";
                            await LoadDropdowns();
                            return View(entry);
                        }

                        // Check if truck is coming from different terminal
                        if (exitRecord.TmsTruckEntry.UnitId == userTerminalId)
                        {
                            ModelState.AddModelError("InterchangeNo",
                                "Interchange must be from a different terminal");
                            TempData["ErrorMessage"] = "Interchange must be from a different terminal";
                            await LoadDropdowns();
                            return View(entry);
                        }

                        // Check if interchange was already used
                        var existingInterchangeEntry = await _context.TmsTruckEntries
                            .Where(e => e.InterchangeNo == entry.InterchangeNo).FirstOrDefaultAsync();

                        if (existingInterchangeEntry != null)
                        {
                            ModelState.AddModelError("InterchangeNo",
                                "This interchange number has already been used");
                            TempData["ErrorMessage"] = "This interchange number has already been used";
                            await LoadDropdowns();
                            return View(entry);
                        }

                        var exitActivity = await _context.TmsActivities.Where(i =>
                            i.TmsTruckEntryId == exitRecord.TmsTruckEntryId &&
                            i.ActivityType == ActivityType.ExitPortGate).FirstOrDefaultAsync();

                        if (exitActivity != null)
                        {
                            exitActivity.Status = ActivityStatus.Completed;
                            exitActivity.Notes = $"Arrived at destination terminal {userTerminalId}";
                            exitActivity.TmsTruckEntry.Arrival = true;
                            _context.Update(exitActivity);
                            _context.Update(exitActivity.TmsTruckEntry);
                        }
                    }
                    else
                    {
                        if (truckAssignment != null)
                        {
                            // Truck is assigned to some terminal - check if it's this one
                            if (truckAssignment.UnitId != userTerminalId)
                            {
                                ModelState.AddModelError("TmsTruckRegisterId",
                                    "This truck is assigned to another terminal today");
                                await LoadDropdowns();
                                TempData["ErrorMessage"] = "This truck is assigned to another terminal today";
                                return View(entry);
                            }
                        }
                    }




                    // Validate truck isn't already in terminal
                    var existingEntry = await _context.TmsTruckEntries
                        .AnyAsync(e => e.TmsTruckRegisterId == entry.TmsTruckRegisterId &&
                                       e.Status != EntryStatus.Completed &&
                                       e.Status != EntryStatus.Cancelled);

                    if (existingEntry)
                    {
                        ModelState.AddModelError("", "This truck already has an active entry");
                        TempData["ErrorMessage"] = "This truck already has an active entry";
                    }
                    else
                    {


                        entry.UnitId = _dataHelper.getUserLocation();
                        entry.Status = EntryStatus.In_Terminal;
                        entry.DateAdded = DateTime.Now;
                        entry.AddedBy = _dataHelper.GetLoggedInuser(); // Your user tracking method

                        _context.Add(entry);
                        await _context.SaveChangesAsync();

                        // Manually load Truck Register navigation property
                        await _context.Entry(entry).Reference(e => e.TmsTruckRegister).LoadAsync();


                        bool interchangeExists = false;
                        if (!string.IsNullOrEmpty(entry.InterchangeNo))
                        {
                            interchangeExists = await _context.TmsExitTrucks
                                .AnyAsync(e => e.InterchangeNo == entry.InterchangeNo && e.IsDeleted == false);
                        }

                        var testing = "";
                        // Create initial GateIn activity
                        var activity = new TmsActivity
                        {
                            TmsTruckEntryId = entry.Id,
                            ActivityType = interchangeExists ? ActivityType.DestinationEntry : ActivityType.GateIn,
                            UnitId = entry.UnitId,
                            ActivityDateTime = entry.DateArrival,
                            Status = ActivityStatus.Completed,
                            Notes = "Initial gate entry",
                            DateAdded = DateTime.Now,
                            AddedBy = _dataHelper.GetLoggedInuser()
                        };

                        _context.Add(activity);
                        await _context.SaveChangesAsync();

                        TempData["SuccessMessage"] = "Truck gated in successfully!";
                        TempData["SuccessMessage"] = string.IsNullOrEmpty(entry.InterchangeNo)
                            ? $"Truck {entry.TmsTruckRegister?.TruckNo} gate entry recorded successfully!"
                            : $"Interchange delivery #{entry.InterchangeNo} recorded successfully!";
                       // return RedirectToAction(nameof(Create));
                       await LoadDropdowns();
                       return View();
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                }
            }

            await LoadDropdowns();
            return View(entry);
        }

        private async Task LoadDropdowns()
        {
            // Get current user's terminal
            var user = await _userManager.GetUserAsync(User);
            var userTerminalId = user?.Location;

            if (userTerminalId == null)
            {
                throw new ApplicationException("User is not assigned to a terminal");
            }

            // Get today's date (without time component)
            var today = DateTime.Today;

            // Get trucks assigned to this terminal today
            /*  ViewBag.Trucks = await _context.TmsTruckDailyAssignments
                  .Where(a => a.UnitId == userTerminalId &&
                              a.AssignmentDate.Date == today &&
                              a.Status == AssignmentStatus.Active)
                  .Select(a => a.TmsTruckRegister)
                  .Where(t => !t.IsDeleted && t.IsAvailable)
                  // Exclude trucks that already have active entries
                  .Where(t => !_context.TmsTruckEntries.Any(e =>
                      e.TmsTruckRegisterId == t.Id &&
                      e.Status != EntryStatus.Completed &&
                      e.Status != EntryStatus.Cancelled))
                  .OrderBy(t => t.TruckNo)
                  .ToListAsync();

            ViewBag.Trucks = await _context.TmsTruckRegisters
                .Where(t => !t.IsDeleted && t.IsAvailable==true)
                .Where(t =>
                    _context.TmsTruckEntries.Any(e =>
                        e.TmsTruckRegisterId == t.Id &&
                        e.Status == EntryStatus.Completed))
                .OrderBy(t => t.TruckNo)
                .ToListAsync();*/
            
            ViewBag.Trucks = await _context.TmsTruckRegisters
                .Where(t => !t.IsDeleted && t.IsAvailable == true)
                .Where(t => !_context.TmsTruckEntries
                    .Any(e => e.TmsTruckRegisterId == t.Id && e.Status != EntryStatus.Completed))
                .OrderBy(t => t.TruckNo)
                .ToListAsync();

            ViewBag.Drivers = await _context.TmsDriverRegistrations
                .Where(d => !d.IsDeleted)
                .OrderBy(d => d.LastName)
                .ToListAsync();

            ViewBag.Terminals = await _context.Units
                .Where(u => u.UnitName.Contains("Terminal"))
                .OrderBy(u => u.UnitName)
                .ToListAsync();

            // Set the default terminal to user's terminal
            ViewBag.DefaultTerminalId = userTerminalId;
        }

        // Truck entry From Assignment View
        public async Task<IActionResult> EnterTerminal(Guid truckId)
        {
            await LoadDropdowns();
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            var getTruckNo = _context.TmsTruckRegisters.Where(i => i.Id == truckId).FirstOrDefault();
            
            ViewBag.IsAdmin = isAdmin;
            ViewBag.TruckNo = getTruckNo.TruckNo;
            return View("EnterTerminal", new TmsTruckEntry
            {
                DateArrival = DateTime.Now,
                TmsTruckRegisterId = getTruckNo.Id,

            });
        }

        // GET: Entry details
        public async Task<IActionResult> Details(Guid id)
        {
            bool IsAdmin = false;
            
            var getlocationId=_dataHelper.getUserLocation();
            var getLocation=await _context.Units.Where(i=>i.UnitID==getlocationId).FirstOrDefaultAsync();
         //   bool IsTerminal3 = getLocation.UnitName.Contains("MPS") || getLocation.UnitName.Contains("T3");
            
            
            
            var entry = await _context.TmsTruckEntries
                .Include(e => e.TmsTruckRegister)
                .Include(e => e.TmsDriverRegistration)
                .Include(e => e.Unit)
                .Include(e => e.Activities)
                .ThenInclude(a => a.Unit)
                .FirstOrDefaultAsync(e => e.Id == id);
            
            bool IsTerminal3 = entry.Unit.UnitName.Contains("MPS") || getLocation.UnitName.Contains("T3");

            if (entry == null)
            {
                return NotFound();
            }

            var exitTruck = await _context.TmsExitTrucks.Include(i => i.TmsTruckEntry)
                .Include(i => i.TmsTruckEntry.Unit).Include(i => i.AddedBy)
                .FirstOrDefaultAsync(e => e.TmsTruckEntryId == id && !e.IsDeleted);

            ViewBag.ExitTruck = exitTruck;
            ViewBag.IsTerminal3 = IsTerminal3;
            ViewBag.IsAdmin = User.IsInRole("Admin");

            return View(entry);
        }


        #region Activity Actions

        // GET: Add Activity for Truck Entry

        public async Task<IActionResult> AddActivity(Guid entryId)
        {
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            var entry = await _context.TmsTruckEntries
                .Include(e => e.TmsTruckRegister)
                .FirstOrDefaultAsync(e => e.Id == entryId);

            if (entry == null) return NotFound();

            // Fetch existing activity types for this entry from TmsActivity table
            var existingActivityTypes = await _context.TmsActivities
                .Where(a => a.TmsTruckEntryId == entryId)
                .Select(a => a.ActivityType)
                .ToListAsync();

            // Get unassigned activity types
            var excludedActivityTypes = new List<ActivityType>
            {
                ActivityType.ExitPortGate,
                ActivityType.DestinationEntry,
                ActivityType.DestinationExit,
                ActivityType.ContainerLoading
            };
            var allActivityTypes = Enum.GetValues(typeof(ActivityType)).Cast<ActivityType>().ToList();
            var unassignedActivityTypes = allActivityTypes
                .Except(existingActivityTypes) // Exclude already assigned activities
                .Except(excludedActivityTypes) // Exclude the predefined activity types
                .ToList();

            ViewBag.Locations = await _context.Units.ToListAsync();
            ViewBag.Entry = entry;
            ViewBag.IsAdmin = isAdmin;
            ViewBag.UserTerminal = user.Location;
            ViewBag.AvailableActivityTypes = unassignedActivityTypes;

            return View(new TmsActivity
            {
                TmsTruckEntryId = entryId,
                ActivityDateTime = DateTime.Now
            });
        }

        // POST: Save Activity
        [Authorize(Policy = "AddTMSTruckGateinPolicy")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddActivity(TmsActivity activity)
        {
            if (ModelState.IsValid)
            {
                // Validate container number for relevant activities
                if (( /*activity.ActivityType == ActivityType.ContainerScan ||*/
                        activity.ActivityType == ActivityType.ContainerLoading) &&
                    string.IsNullOrEmpty(activity.ContainerNumber))
                {
                    ModelState.AddModelError("ContainerNumber",
                        "Container number is required for this activity");
                }
                else
                {
                    activity.AddedBy = _dataHelper.GetLoggedInuser();
                    _context.Add(activity);

                    // Update entry status if needed
                    if (activity.ActivityType == ActivityType.DestinationExit)
                    {
                        var truckEntry = await _context.TmsTruckEntries.FindAsync(activity.TmsTruckEntryId);
                        if (truckEntry != null)
                        {
                            truckEntry.Status = EntryStatus.Completed;
                        }
                    }

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Activity recorded successfully!";
                    return RedirectToAction(nameof(Details), new { id = activity.TmsTruckEntryId });
                }
            }

            // Reload view data if validation fails
            var entry = await _context.TmsTruckEntries
                .Include(e => e.TmsTruckRegister)
                .FirstOrDefaultAsync(e => e.Id == activity.TmsTruckEntryId);

            ViewBag.Locations = await _context.Units.ToListAsync();
            ViewBag.Entry = entry;

            return View(activity);
        }

        // POST: Complete Activity
        [HttpPost]
        public async Task<IActionResult> CompleteActivity(Guid id)
        {
            var activity = await _context.TmsActivities.FindAsync(id);
            if (activity == null) return NotFound();

            activity.Status = ActivityStatus.Completed;
            activity.ActivityDateTime = DateTime.Now;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = activity.TmsTruckEntryId });
        }

        #endregion


        #region Assigning Container

        [Authorize(Policy = "AssignConatinerPolicy")]
        public async Task<IActionResult> AssignContainer(Guid id)
        {

            var test = TempData["ErrorMessage"];
            var truckEntry = _context.TmsTruckEntries
                .Include(t => t.TmsTruckRegister)
                .FirstOrDefault(t => t.Id == id && t.Status == EntryStatus.In_Terminal);

            if (truckEntry == null)
            {
                TempData["ErrorMessage"] = "Truck entry not found or no longer at terminal";
                return RedirectToAction("Index");
            }

            var model = new TmsAssignContainerViewModel
            {
                TruckId = id,
                TruckNo = truckEntry.TmsTruckRegister.TruckNo,
                AssignedContainers = GetAssignedContainers(id)
            };

            return View(model);
        }
        
        
        
        static int ParseFeet(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            // grab the first number at the start (feet)
            var m = System.Text.RegularExpressions.Regex.Match(s, @"^\s*(\d+)");
            return m.Success ? int.Parse(m.Groups[1].Value) : 0;
        }

        [Authorize(Policy = "AssignConatinerPolicy")]
        [HttpPost]
        public IActionResult SearchContainer(TmsAssignContainerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AssignedContainers = GetAssignedContainers(model.TruckId);
                return View("AssignContainer", model);
            }

            var getLocation = _dataHelper.getUserLocation();
            var terminalName = _context.Units.Where(i => i.UnitID == getLocation).Select(i => i.UnitName).FirstOrDefault();
            var TruckNo=  _context.TmsTruckEntries.Where(i=>i.Id==model.TruckId).Include(i=>i.TmsTruckRegister).Select(i=>i.TmsTruckRegister.TruckNo).FirstOrDefault();

            // Check if container exists and is available
            IQueryable<ContainerSearchResult> containerQuery;

            if (terminalName != null && (terminalName.Contains("T3") || terminalName.Contains("MPS")))
            {
                // Search in TmsContainerUploads for T3 or MPS locations
                containerQuery = from cu in _context.TmsContainerUploads
                    where cu.ContainerNumber == model.ContainerNo
                    select new ContainerSearchResult
                    {
                        ContainerNo = cu.ContainerNumber,
                        //ContainerId = cu. ?? 0, // Assuming ContainerId is nullable in uploads
                        Size = cu.ContainerSize.Contains("22") ? 20 :
                            (cu.ContainerSize.Contains("42") || cu.ContainerSize.Contains("45")) ? 40 : 0,
                        GateInDate = cu.UploadDate, // Using upload date as fallback
                        SessionContainerId = 0, // Not available in uploads
                        DeliveryOrderId = 0, // Not available in uploads
                        uploadedContainerId = cu.Id.ToString(),
                    };
            }
           /* else
            {
                // Check if container exists and is available
                containerQuery = from sc in _cdb.TmsSessionContainers
                    join tc in _cdb.TmsContainers on sc.ContainerId equals tc.ContainerId
                    join gi in _cdb.TmsGaterecord on Convert.ToInt32(sc.SessionContainerId) equals gi.SessionContainerId
                    join vo in _cdb.TmsVoyages on gi.VoyageId equals vo.VoyageId
                    join sh in _cdb.TmsVessels on vo.VesselId equals sh.VesselId 
                   // join ic in _cdb.TmsInvoiceContainers on sc.SessionContainerId equals ic.SessionContainerId
                   // join ip in _cdb.TmsInvoices on ic.InvoiceId equals ip.InvoiceId
                    join iso in _cdb.TmsIsoContainerSizeCodes on tc.ContainerSizeId equals iso.ContainerSizeId 
                    from ic in _cdb.TmsInvoiceContainers.Where(x => x.SessionContainerId == sc.SessionContainerId).DefaultIfEmpty()
                    from ip in _cdb.TmsInvoices.Where(x => x.InvoiceId == (ic != null ? ic.InvoiceId : 0)).DefaultIfEmpty()
                    where tc.ContainerNumber == model.ContainerNo
                          //&& sc.TradeTypeId == 3
                          && gi.GateRecordTypeId == 1
                    select new ContainerSearchResult
                    {
                        ContainerNo = tc.ContainerNumber,
                        ContainerId = tc.ContainerId,
                        Size =ParseFeet(iso.LengthImperial) ,
                           /// tc.ContainerSizeId == 17 ? 20 :
                          //  tc.ContainerSizeId == 49 ? 40 :
                            //(int)(tc.ContainerSizeId ?? 0),
                        GateInDate = gi.GateRecordDate.Value,
                        SessionContainerId = (int)(sc.SessionContainerId),
                       // DeliveryOrderId = (int)(ip.DeliveryOrderId),
                       DeliveryOrderId = ip != null ? (int)ip.DeliveryOrderId : 0,
                        ShippingId=(int)sc.ShippingLineId,
                        vesselName = sh.VesselName,
                        voyageNumber = vo.VoyageReference,
                        VoyageRotation = vo.RotationNumber,
                        VesselArrivalDate =Convert.ToDateTime(vo.ActualArrival),
                    };
            }
            */
            else
            {
                // Check if container exists and get the most recent record only
                 containerQuery = from sc in _cdb.TmsSessionContainers
                    join tc in _cdb.TmsContainers on sc.ContainerId equals tc.ContainerId
                    join gi in _cdb.TmsGaterecord on Convert.ToInt32(sc.SessionContainerId) equals gi.SessionContainerId
                    join vo in _cdb.TmsVoyages on gi.VoyageId equals vo.VoyageId
                    join sh in _cdb.TmsVessels on vo.VesselId equals sh.VesselId
                    join iso in _cdb.TmsIsoContainerSizeCodes on tc.ContainerSizeId equals iso.ContainerSizeId
                    from ic in _cdb.TmsInvoiceContainers
                        .Where(x => x.SessionContainerId == sc.SessionContainerId)
                        .DefaultIfEmpty()
                    from ip in _cdb.TmsInvoices
                        .Where(x => x.InvoiceId == (ic != null ? ic.InvoiceId : 0))
                        .DefaultIfEmpty()
                    where tc.ContainerNumber == model.ContainerNo
                          && gi.GateRecordTypeId == 1 // gate-in only
                    orderby gi.GateRecordDate descending // latest first
                    select new ContainerSearchResult
                    {
                        ContainerNo = tc.ContainerNumber,
                        ContainerId = tc.ContainerId,
                        Size = ParseFeet(iso.LengthImperial),
                        GateInDate = gi.GateRecordDate.Value,
                        SessionContainerId = (int)sc.SessionContainerId,
                        DeliveryOrderId = ip != null ? (int)ip.DeliveryOrderId : 0,
                        ShippingId = (int)sc.ShippingLineId,
                        vesselName = sh.VesselName,
                        voyageNumber = vo.VoyageReference,
                        VoyageRotation = vo.RotationNumber,
                        VesselArrivalDate = Convert.ToDateTime(vo.ActualArrival)
                    };
            }


            var container = containerQuery.FirstOrDefault();

            if (container == null)
            {
                TempData["ErrorMessage"] = $"{model.ContainerNo} not found or not available for assignment";
                model.AssignedContainers = GetAssignedContainers(model.TruckId);
                model.TruckNo = TruckNo;
                return View("AssignContainer", model);
            }

            // Check if already assigned to this truck
            //var isAssigned = _context.TmsContainerAssignments.Any(a => a.ContainerID == container.ContainerId&& a.TmsTruckEntryId == model.TruckId);

            var isT3OrMPS = terminalName.Contains("T3") || terminalName.Contains("3") || terminalName.Contains("MPS");

            var isAssigned = _context.TmsContainerAssignments
                .Any(a =>
                    (isT3OrMPS
                        ? a.uploadedContainerId == container.uploadedContainerId
                        : a.ContainerID == container.ContainerId) &&
                    !a.IsDeleted && a.TmsTruckEntryId == model.TruckId);


            if (isAssigned)
            {
                TempData["ErrorMessage"] = $"{model.ContainerNo} is already assigned to this truck";
                model.AssignedContainers = GetAssignedContainers(model.TruckId);
                model.TruckNo = TruckNo;
                return View("AssignContainer", model);
            }

            model.SearchResults = new List<ContainerSearchResult> { container };
            // model.uploadedContainerId=container.uploadedContainerId;
            model.AssignedContainers = GetAssignedContainers(model.TruckId);
        

            model.TruckNo = TruckNo;
            return View("AssignContainer", model);
        }

        [Authorize(Policy = "AssignConatinerPolicy")]
        private List<AssignedContainer> GetAssignedContainers(Guid truckId)
        {
            return _context.TmsContainerAssignments
                .Include(a => a.AddedBy)
                .Where(a => a.TmsTruckEntryId == truckId && a.TmsTruckEntry.Status == EntryStatus.In_Terminal &&
                            a.IsDeleted == false)
                .Select(a => new AssignedContainer
                {
                    AssignmentId = a.Id,
                    ContainerNo = a.containerNo,
                    ContainerSize = a.ContainerSize,
                    LoadingStatus = a.ContainerLoadingSatus,
                    DateLoaded = a.DateAdded,
                    AddedBy = a.AddedBy.FirstName
                })
                .ToList();
        }

        [Authorize(Policy = "AssignConatinerPolicy")]
        [HttpPost]
        public async Task<IActionResult> AddContainer(TmsAssignContainerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid container assignment data";
                return RedirectToAction("AssignContainer", new { id = model.TruckId });
            }

            try
            {
                // Validate container exists
                /*  var container = await _cdb.TmsContainers
                      .FirstOrDefaultAsync(c => c.ContainerId == model.ContainerID);

                  if (container == null)
                  {
                      TempData["ErrorMessage"] = "Container not found";
                      return RedirectToAction("AssignContainer", new { id = model.Id });
                  }*/

                var CurrentLocation = _dataHelper.getUserLocation();
                var Terminal = await _context.Units.Where(i => i.UnitID == CurrentLocation).FirstOrDefaultAsync();



                // Determine the assignment criteria based on terminal type
                var isT3OrMPS = Terminal.UnitName.Contains("T3") || Terminal.UnitName.Contains("3") ||
                                Terminal.UnitName.Contains("MPS");

                var existingFullAssignment = await _context.TmsContainerAssignments
                    .FirstOrDefaultAsync(a =>
                        (isT3OrMPS
                            ? a.uploadedContainerId == model.uploadedContainerId
                            : a.ContainerID == model.ContainerId) &&
                        !a.IsDeleted &&
                        a.GateinDate == model.GateInDate);



                if (existingFullAssignment != null)
                {
                    TempData["ErrorMessage"] = "Container already assigned as full to another truck";
                    return RedirectToAction("AssignContainer", new { id = model.TruckId });
                }
                
                // Fetch existing containers for the truck
                var existingAssignments = await _context.TmsContainerAssignments
                    .Where(a => a.TmsTruckEntryId == model.TruckId && !a.IsDeleted)
                    .ToListAsync();

                if (model.Size == 40)
                {
                    if (existingAssignments.Any())
                    {
                        TempData["ErrorMessage"] = "Cannot assign 40ft container. Truck already has assigned container(s).";
                        return RedirectToAction("AssignContainer", new { id = model.TruckId });
                    }
                }
               else if (model.Size == 45)
                {
                    if (existingAssignments.Any())
                    {
                        TempData["ErrorMessage"] = "Cannot assign 45ft container. Truck already has assigned container(s).";
                        return RedirectToAction("AssignContainer", new { id = model.TruckId });
                    }
                }
                else if (model.Size == 20)
                {
                    int existing20ftCount = existingAssignments.Count(a => a.ContainerSize == 20);
                    if (existingAssignments.Any(a => a.ContainerSize == 40) || existing20ftCount >= 2)
                    {
                        TempData["ErrorMessage"] = "Cannot assign 20ft container. Either a 40ft is already assigned or two 20ft containers exist.";
                        return RedirectToAction("AssignContainer", new { id = model.TruckId });
                    }
                }

                // Create new assignment
                var assignment = new TmsContainerAssignment
                {
                    TmsTruckEntryId = model.TruckId,
                    ContainerID = model.ContainerId,
                    containerNo = model.ContainerNo,
                    ContainerSize = model.Size,
                    ContainerLoadingSatus = model.LoadingType,
                    DateAdded = DateTime.UtcNow,
                    GateinDate = model.GateInDate,
                    AddedBy = _dataHelper.GetLoggedInuser(),
                    IsDeleted = false,
                    SessionContainerID = model.SessionContainerId,
                    DeliveryOrderId = model.DeliveryOrderId,
                    ShippingLineId = model.ShippingId,
                    voyageNumber = model.voyageNumber,
                    VoyageRotation = model.VoyageRotation,
                    vesselName = model.vesselName,
                    VesselArrivalDate = model.VesselArrivalDate,
                };

                _context.TmsContainerAssignments.Add(assignment);
                await _context.SaveChangesAsync();

               // TempData["SuccessMessage"] = "Container assigned successfully";
                TempData["successMessage"] = $"{model.ContainerNo} Container assigned successfully";
                return RedirectToAction("AssignContainer", new { id = model.TruckId });
            }
            catch (Exception ex)
            {
                // Log the exception
                TempData["ErrorMessage"] = "An error occurred while assigning the container";
                return RedirectToAction("AssignContainer", new { id = model.TruckId });
            }
        }


        /* [HttpPost]
         [ValidateAntiForgeryToken]*/
        [Authorize(Policy = "AssignConatinerPolicy")]
        public async Task<IActionResult> DeleteAssignment(Guid id)
        {
            try
            {
                var assignment = await _context.TmsContainerAssignments
                    .Include(a => a.TmsTruckEntry)
                    .FirstOrDefaultAsync(a => a.Id == id && a.IsDeleted == false);

                if (assignment == null)
                {
                    TempData["ErrorMessage"] = "Assignment not found";
                    return RedirectToAction("Index");
                }

                // Check if truck is still at terminal
                if (assignment.TmsTruckEntry.Status.Equals(EntryStatus.Completed))
                {
                    TempData["ErrorMessage"] = "Cannot remove container - truck has left the terminal";
                    TempData.Keep("ErrorMessage");
                    return RedirectToAction("AssignContainer", new { id = assignment.TmsTruckEntryId });
                }

                // Soft delete the assignment
                assignment.IsDeleted = true;
                assignment.DeletedBy = _dataHelper.GetLoggedInuser();
                assignment.DateDeleted = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Container assignment removed successfully";
                TempData.Keep("SuccessMessage");
                ViewData["SuccessMessage"] = "Test message";
                return RedirectToAction("AssignContainer", new { id = assignment.TmsTruckEntryId });
            }
            catch (Exception ex)
            {
                // Log the exception
                TempData["ErrorMessage"] = "An error occurred while removing the assignment";
                TempData.Keep("ErrorMessage");
                return RedirectToAction("Index");
            }
        }




        #endregion

        #region Expecting Truck

        public async Task<IActionResult> TmsExpectedTrucks(string searchString, int? pageNumber, int pageSize = 10)
        {
            var userTerminalId = _dataHelper.getUserLocation();
            var getLocation = await _context.Units.Where(i => i.UnitID == userTerminalId).FirstOrDefaultAsync();

            if (userTerminalId == null)
            {
                return Unauthorized();
            }

            // Get trucks that exited from this terminal but haven't arrived at destination
            bool isTerminal2 = getLocation.UnitName?.Contains("2", StringComparison.OrdinalIgnoreCase) ?? false;

            var transitQuery = _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsTruckRegister)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.TmsDriverRegistration)
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(te => te.Unit) // Departure terminal
                .Where(e =>
                    (
                        // ✅ Terminal 2 users
                        isTerminal2 &&
                        (
                            // Trucks destined for Terminal 2 (no restriction on origin)
                            e.DestinationTerminal == getLocation.UnitName

                            // OR trucks destined for GJT, but only if departed from MPS
                            || (e.DestinationTerminal == "GJT Terminal" && e.TmsTruckEntry.Unit.UnitName.Contains("MPS"))
                            // OR trucks destined for Reefer, but only if departed from MPS
                            || (e.DestinationTerminal == "Reefer Terminal" && e.TmsTruckEntry.Unit.UnitName.Contains("MPS"))
                        )
                        ||

                        // ✅ Non-Terminal 2 users: only trucks going to their terminal
                        (!isTerminal2 && e.DestinationTerminal == getLocation.UnitName)
                    )
                    && e.Exited
                    && /*e.TmsTruckEntry.Arrival!=true*/ !_context.TmsTruckEntries.Any(te =>
                        /*te.Arrival==true &&*/
                        te.InterchangeNo == e.InterchangeNo )
                )
                .OrderByDescending(e => e.DateAdded)
                .Select(e => new TmsTransitTruckViewModel
                {
                    ExitRecord = e,
                    TruckNo = e.TmsTruckEntry.TmsTruckRegister.TruckNo,
                    DriverName = e.TmsTruckEntry.TmsDriverRegistration.FirstName + " " +
                                 e.TmsTruckEntry.TmsDriverRegistration.LastName,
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

            var paginatedTransit = await ApplicationClass.PaginatedList<TmsTransitTruckViewModel>.CreateAsync(
                transitQuery.AsNoTracking(),
                pageNumber ?? 1,
                pageSize);

            ViewBag.Terminal = getLocation.UnitName;
            ViewBag.Drivers = await _context.TmsDriverRegistrations
                .Where(d => !d.IsDeleted)
                .OrderBy(d => d.LastName)
                .ToListAsync();


            return View(paginatedTransit);
        }


        [HttpGet]
        public async Task<IActionResult> ViewTruckDetails(string interchangeNo)
        {
            var locationId = _dataHelper.getUserLocation();
            var isAdmin = _dataHelper.IsCurrentUserAdmin();
            var availableTrucks = await _context.TmsExitTrucks.Include(i => i.TmsTruckEntry)
                .Include(t => t.TmsTruckEntry.TmsTruckRegister)
                .Where(t => t.InterchangeNo == interchangeNo && t.IsDeleted == false).FirstOrDefaultAsync();

            var viewModel = await BuildInterchangeViewModel(availableTrucks.TmsTruckEntryId.Value);

            return View(viewModel);

        }

        private async Task<TmsInterchangeViewModel> BuildInterchangeViewModel(Guid truckEntryId)
        {
            // Load truck entry
            var truckEntry = await _context.TmsTruckEntries
                .Include(i => i.Unit)
                .Include(t => t.TmsTruckRegister)
                .Include(t => t.TmsDriverRegistration)
                .FirstOrDefaultAsync(t => t.Id == truckEntryId);

            if (truckEntry == null)
                return null;

            // Assigned containers for this truck
            var assignedContainers = await _context.TmsContainerAssignments
                .Include(a => a.AddedBy)
                .Where(a => a.TmsTruckEntryId == truckEntryId && !a.IsDeleted)
                .ToListAsync();

            // Get existing interchange (if any)
            var interchange = await _context.TmsInterchanges
                .FirstOrDefaultAsync(e => e.TmsTruckEntryId == truckEntryId && !e.IsDeleted);


            var exitInterchange = await _context.TmsExitTrucks
                .FirstOrDefaultAsync(e => e.TmsTruckEntryId == truckEntryId && !e.IsDeleted);


            // Get container assignment IDs
            var assignmentIds = assignedContainers.Select(a => a.Id).ToList();

            // Get related container conditions
            var conditions = await _context.TmsContainerConditions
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
                    InterchangeNo = exitInterchange?.InterchangeNo,
                    ExitDate = exitInterchange.DateExit.Value,

                    AssignedContainers = assignedContainers.Select(a => new ContainerAssignmentDto
                    {
                        ContainerNo = a.containerNo ?? "N/A",
                        Size = a.ContainerSize,
                        LoadingStatus = a.ContainerLoadingSatus ?? "N/A",
                        DateLoaded = a.DateAdded,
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
                        : new List<string> { "N/A" }
                };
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
                InterchangeNo = exitInterchange?.InterchangeNo,
                ExitDate = exitInterchange.DateExit.Value,

                AssignedContainers = assignedContainers.Select(a => new ContainerAssignmentDto
                {
                    ContainerNo = a.containerNo ?? "N/A",
                    Size = a.ContainerSize,
                    LoadingStatus = a.ContainerLoadingSatus ?? "N/A",
                    DateLoaded = a.DateAdded,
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
                    : new List<string> { "N/A" }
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
                return result;
            }

            try
            {
                var doIds = assignments
                    .Select(a => a.DeliveryOrderId)
                    .Distinct()
                    .ToList();

                if (!doIds.Any()) return result;

                // Step 1: Load delivery orders from MySQL (Conbis)
                var deliveryOrders = await _cdb.TmsDeliveryOrders
                    .Where(i => doIds.Contains((int)i.DeliveryOrderId))
                    .ToListAsync();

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
            }

            return result;
        }


        [Authorize(Policy = "AddTMSTruckGateinPolicy")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddExpectedTruck(TmsTruckEntry entry)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _userManager.GetUserAsync(User);
                    var userTerminalId = user?.Location;
                    var today = DateTime.Today.Date;

                    // Check truck assignment status
                    var truckAssignment = await _context.TmsTruckDailyAssignments
                        .FirstOrDefaultAsync(a =>
                            a.TmsTruckRegisterId == entry.TmsTruckRegisterId && a.AssignmentDate.Date == today &&
                            a.Status == AssignmentStatus.Active);

                    if (!string.IsNullOrEmpty(entry.InterchangeNo))
                    {
                        // Validate interchange exists and truck is coming from another terminal
                        var exitRecord = await _context.TmsExitTrucks.Include(i => i.TmsTruckEntry)
                            .FirstOrDefaultAsync(i => i.InterchangeNo == entry.InterchangeNo);

                        if (exitRecord == null)
                        {
                            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                            {
                                return Json(new { success = false, message = "Invalid interchange number" });
                            }

                            ModelState.AddModelError("InterchangeNo", "Invalid interchange number");
                            TempData["ErrorMessage"] = "Invalid interchange number";
                            await LoadDropdowns();
                            return RedirectToAction("TmsExpectedTrucks");
                        }

                        // Check if truck is coming from different terminal
                        if (exitRecord.TmsTruckEntry.UnitId == userTerminalId)
                        {
                            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                            {
                                return Json(new
                                    { success = false, message = "Interchange must be from a different terminal" });
                            }

                            ModelState.AddModelError("InterchangeNo", "Interchange must be from a different terminal");
                            TempData["ErrorMessage"] = "Interchange must be from a different terminal";
                            await LoadDropdowns();
                            return RedirectToAction("TmsExpectedTrucks");
                        }

                        // Check if interchange was already used
                        var existingInterchangeEntry = await _context.TmsTruckEntries
                            .Where(e => e.InterchangeNo == entry.InterchangeNo).FirstOrDefaultAsync();

                        if (existingInterchangeEntry != null)
                        {
                            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                            {
                                return Json(new
                                    { success = false, message = "This interchange number has already been used" });
                            }

                            ModelState.AddModelError("InterchangeNo", "This interchange number has already been used");
                            TempData["ErrorMessage"] = "This interchange number has already been used";
                            await LoadDropdowns();
                            return RedirectToAction("TmsExpectedTrucks");
                        }

                        var exitActivity = await _context.TmsActivities.Where(i =>
                            i.TmsTruckEntryId == exitRecord.TmsTruckEntryId &&
                            i.ActivityType == ActivityType.ExitPortGate).FirstOrDefaultAsync();

                        if (exitActivity != null)
                        {
                            exitActivity.Status = ActivityStatus.Completed;
                            exitActivity.Notes = $"Arrived at destination terminal {userTerminalId}";
                            exitActivity.TmsTruckEntry.Arrival = true;
                            _context.Update(exitActivity);
                            _context.Update(exitActivity.TmsTruckEntry);
                        }
                    }
                    else
                    {
                        if (truckAssignment != null)
                        {
                            // Truck is assigned to some terminal - check if it's this one
                            if (truckAssignment.UnitId != userTerminalId)
                            {
                                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                                {
                                    return Json(new
                                    {
                                        success = false, message = "This truck is assigned to another terminal today"
                                    });
                                }

                                ModelState.AddModelError("TmsTruckRegisterId",
                                    "This truck is assigned to another terminal today");
                                await LoadDropdowns();
                                TempData["ErrorMessage"] = "This truck is assigned to another terminal today";
                                return RedirectToAction("TmsExpectedTrucks");
                            }
                        }
                    }

                    // Validate truck isn't already in terminal
                    var existingEntry = await _context.TmsTruckEntries
                        .AnyAsync(e => e.TmsTruckRegisterId == entry.TmsTruckRegisterId &&
                                       e.Status != EntryStatus.Completed &&
                                       e.Status != EntryStatus.Cancelled);

                    if (existingEntry)
                    {
                        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        {
                            return Json(new { success = false, message = "This truck already has an active entry" });
                        }

                        ModelState.AddModelError("", "This truck already has an active entry");
                        TempData["ErrorMessage"] = "This truck already has an active entry";
                    }
                    else
                    {
                        entry.UnitId = _dataHelper.getUserLocation();
                        entry.Status = EntryStatus.In_Terminal;
                        entry.DateAdded = DateTime.Now;
                        entry.AddedBy = _dataHelper.GetLoggedInuser();

                        _context.Add(entry);
                        await _context.SaveChangesAsync();

                        await _context.Entry(entry).Reference(e => e.TmsTruckRegister).LoadAsync();

                        bool interchangeExists = false;
                        if (!string.IsNullOrEmpty(entry.InterchangeNo))
                        {
                            interchangeExists = await _context.TmsExitTrucks
                                .AnyAsync(e => e.InterchangeNo == entry.InterchangeNo && e.IsDeleted == false);
                        }

                        var activity = new TmsActivity
                        {
                            TmsTruckEntryId = entry.Id,
                            ActivityType = interchangeExists ? ActivityType.DestinationEntry : ActivityType.GateIn,
                            UnitId = entry.UnitId,
                            ActivityDateTime = entry.DateArrival,
                            Status = ActivityStatus.Completed,
                            Notes = "Initial gate entry",
                            DateAdded = DateTime.Now,
                            AddedBy = _dataHelper.GetLoggedInuser()
                        };

                        _context.Add(activity);
                        await _context.SaveChangesAsync();

                        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        {
                            return Json(new
                            {
                                success = true,
                                redirect = Url.Action("TmsExpectedTrucks"),
                                message = string.IsNullOrEmpty(entry.InterchangeNo)
                                    ? $"Truck {entry.TmsTruckRegister?.TruckNo} gate entry recorded successfully!"
                                    : $"Interchange delivery #{entry.InterchangeNo} recorded successfully!"
                            });
                        }

                        TempData["SuccessMessage"] = string.IsNullOrEmpty(entry.InterchangeNo)
                            ? $"Truck {entry.TmsTruckRegister?.TruckNo} gate entry recorded successfully!"
                            : $"Interchange delivery #{entry.InterchangeNo} recorded successfully!";
                        return RedirectToAction(nameof(TmsExpectedTrucks));
                    }
                }
                catch (Exception ex)
                {
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = false, message = ex.Message });
                    }

                    ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                }
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join("\n", errors) });
            }

            await LoadDropdowns();
            return RedirectToAction("TmsExpectedTrucks");
        }
        
        #endregion


        #region add Destination

        [HttpGet]
        public async Task<IActionResult> AddDestination(Guid entryId, bool isEdit=false)
        {
            var truckEntry = await _context.TmsTruckEntries
                .Include(t => t.TmsTruckRegister).Include(i=>i.Unit)
                .FirstOrDefaultAsync(t => t.Id == entryId);
    
            if (truckEntry == null)
            {
                return NotFound();
            }
    
            var model = new TmsExitTruck
            {
                TmsTruckEntryId = entryId,
                TmsTruckEntry = truckEntry
               // DateExit = DateTime.Now // Default to current time
            };
    
            // Get list of terminals for dropdown
            ViewBag.Terminals = await _context.Units.Where(i=>i.IsDeleted==false && i.UnitName.Contains("Terminal")).ToListAsync();
            ViewBag.IsEdit = isEdit;
    
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveDestination(TmsExitTruck model)
        {
            if (ModelState.IsValid)
            {
                if (model.Id == Guid.Empty)
                {


                    // Set additional properties
                    model.DestinationAddedBy = _dataHelper.GetLoggedInuser(); // Assuming you have user extension method
                    model.DestinationAddedDate = DateTime.Now;

                    _context.Add(model);
                   
                }
                else
                {
                    var existingExit = await _context.TmsExitTrucks.FindAsync(model.Id);
                    if (existingExit == null)
                    {
                        return NotFound();
                    }

                    // Update only the fields that should change
                    existingExit.DestinationTerminal = model.DestinationTerminal;
                    existingExit.InterchangeNo = model.InterchangeNo;
                
                    // For audit purposes
                    existingExit.DestinationAddedBy = _dataHelper.GetLoggedInuser();
                    existingExit.DestinationAddedDate = DateTime.Now;
                
                    _context.Update(existingExit);
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = model.TmsTruckEntryId });
            }
    
            // If we got this far, something failed, redisplay form
            ViewBag.Terminals = await _context.Units.ToListAsync();
            return View("AddDestination", model);
        }
        
        [HttpGet]
        public async Task<IActionResult> EditDestination(Guid id)
        {
            var exitTruck = await _context.TmsExitTrucks
                .Include(e => e.TmsTruckEntry)
                .ThenInclude(t => t.TmsTruckRegister)
                .FirstOrDefaultAsync(e => e.Id == id);
    
            if (exitTruck == null)
            {
                return NotFound();
            }
    
            ViewBag.Terminals = await _context.Units
                .Where(i => i.IsDeleted == false && i.UnitName.Contains("Terminal"))
                .ToListAsync();
    
            return View("AddDestination", exitTruck); // Reuse the AddDestination view
        }

        #endregion
        
        
        #region Recieve Truck and Condition

        [Authorize(Policy = "ReceiveTMSTruckPolicy")]
        [HttpGet]
        public IActionResult SearchReceiveTruck()
        {
            return View(new ReceiveTruckViewModel());
        }
        
        [Authorize(Policy = "ReceiveTMSTruckPolicy")]
        [HttpPost]
        public async Task<IActionResult> SearchReceiveTruck(string SearchInterchangeNo)
        {
            if (string.IsNullOrWhiteSpace(SearchInterchangeNo))
            {
                return View(new ReceiveTruckViewModel
                {
                    ErrorMessage = "Please enter a valid Interchange Number."
                });
            }

            // Get Exit Truck record
            var getTruckDetails = await _context.TmsExitTrucks
                .Include(i => i.TmsTruckEntry)
                .ThenInclude(te => te.TmsTruckRegister)
                .Include(i => i.TmsTruckEntry.Unit)
                .Include(i=>i.TmsTruckEntry.TmsDriverRegistration)
                .FirstOrDefaultAsync(i => i.InterchangeNo == SearchInterchangeNo);

            if (getTruckDetails == null)
            {
                return View(new ReceiveTruckViewModel
                {
                    SearchInterchangeNo = SearchInterchangeNo,
                    ErrorMessage = "No truck found with the provided Interchange Number."
                });
            }
            
            var checkForReceive= await _context.TmsInterchanges.Where(i=>i.InterchangeNo==SearchInterchangeNo && i.IsDeleted==false).FirstOrDefaultAsync();
            if (checkForReceive.IsReceived == true)
            {
                return View(new ReceiveTruckViewModel
                {
                    SearchInterchangeNo = SearchInterchangeNo,
                    ErrorMessage = "Truck found with the provided Interchange Number."+SearchInterchangeNo+" has already been Received"
                });
            }

            // Get assigned containers
            var assignedContainers = await _context.TmsContainerAssignments
                .Where(a => a.TmsTruckEntryId == getTruckDetails.TmsTruckEntryId && !a.IsDeleted)
                .Include(a => a.AddedBy)
                .ToListAsync();

            var containerViewModels = assignedContainers.Select(c => new AssignedContainerViewModel
            {
                ContainerNo = c.containerNo,
                Size = c.ContainerSize,
                LoadingStatus = c.ContainerLoadingSatus,
                DateLoaded = c.GateinDate,
                AddedBy = c.AddedBy?.FirstName+" "+c.AddedBy?.LastName ?? "N/A"
            }).ToList();
            
            //Container Condition
            var containerConditions = await _context.TmsReceivedContainerConditions
                .Where(a => a.InterchangeNo == SearchInterchangeNo && !a.IsDeleted).Include(i=>i.TmsContainerAssignment)
                .Include(i=>i.ConditionTypes)
                .Include(a => a.AddedBy)
                .ToListAsync();
            
            var containerConditionsViewModels = containerConditions.Select(c => new ReceiveContainerConditionViewModel
            {
                ContainerNo = c.TmsContainerAssignment.containerNo,
                Condition = c.ConditionTypes.conditionType,
                DamagePart = c.damagePart,
                Description = c.DamageDescription,
                DateAdded = c.DateAdded,
                AddedBy = c.AddedBy?.FirstName+" "+c.AddedBy?.LastName ?? "N/A"
            }).ToList();

            // Build and return view model
            var vm = new ReceiveTruckViewModel
            {
                SearchInterchangeNo = SearchInterchangeNo,
                InterchangeNo = getTruckDetails.InterchangeNo,
                TruckNo = getTruckDetails.TmsTruckEntry?.TmsTruckRegister?.TruckNo,
                DriverName = getTruckDetails.TmsTruckEntry.TmsDriverRegistration?.FirstName + " " + getTruckDetails.TmsTruckEntry.TmsDriverRegistration?.LastName ?? "N/A",
                ExitDate = getTruckDetails.DateExit,
                TruckEntryId = getTruckDetails.TmsTruckEntryId.Value,
                AssignedContainers = containerViewModels,
                ContainerCondition = containerConditionsViewModels,
            };

            return View(vm);
        }
        
        [Authorize(Policy = "ReceiveTMSTruckPolicy")]
             public async Task<IActionResult> SearchReceiveTruckFromCondition(string SearchInterchangeNo)
        {
            if (string.IsNullOrWhiteSpace(SearchInterchangeNo))
            {
                return View("SearchReceiveTruck",new ReceiveTruckViewModel
                {
                    ErrorMessage = "Please enter a valid Interchange Number."
                });
            }

            // Get Exit Truck record
            var getTruckDetails = await _context.TmsExitTrucks
                .Include(i => i.TmsTruckEntry)
                .ThenInclude(te => te.TmsTruckRegister)
                .Include(i => i.TmsTruckEntry.Unit)
                .Include(i=>i.TmsTruckEntry.TmsDriverRegistration)
                .FirstOrDefaultAsync(i => i.InterchangeNo == SearchInterchangeNo);

            if (getTruckDetails == null)
            {
                return View("SearchReceiveTruck",new ReceiveTruckViewModel
                {
                    SearchInterchangeNo = SearchInterchangeNo,
                    ErrorMessage = "No truck found with the provided Interchange Number."
                });
            }

            // Get assigned containers
            var assignedContainers = await _context.TmsContainerAssignments
                .Where(a => a.TmsTruckEntryId == getTruckDetails.TmsTruckEntryId && !a.IsDeleted)
                .Include(a => a.AddedBy)
                .ToListAsync();

            var containerViewModels = assignedContainers.Select(c => new AssignedContainerViewModel
            {
                ContainerNo = c.containerNo,
                Size = c.ContainerSize,
                LoadingStatus = c.ContainerLoadingSatus,
                DateLoaded = c.GateinDate,
                AddedBy = c.AddedBy?.FirstName+" "+c.AddedBy?.LastName ?? "N/A"
            }).ToList();
            
            //Container Condition
            var containerConditions = await _context.TmsReceivedContainerConditions
                .Where(a => a.InterchangeNo == SearchInterchangeNo && !a.IsDeleted).Include(i=>i.TmsContainerAssignment)
                .Include(i=>i.ConditionTypes)
                .Include(a => a.AddedBy)
                .ToListAsync();
            
            var containerConditionsViewModels = containerConditions.Select(c => new ReceiveContainerConditionViewModel
            {
                ContainerNo = c.TmsContainerAssignment.containerNo,
                Condition = c.ConditionTypes.conditionType,
                DamagePart = c.damagePart,
                Description = c.DamageDescription,
                DateAdded = c.DateAdded,
                AddedBy = c.AddedBy?.FirstName+" "+c.AddedBy?.LastName ?? "N/A"
            }).ToList();

            // Build and return view model
            var vm = new ReceiveTruckViewModel
            {
                SearchInterchangeNo = SearchInterchangeNo,
                InterchangeNo = getTruckDetails.InterchangeNo,
                TruckNo = getTruckDetails.TmsTruckEntry?.TmsTruckRegister?.TruckNo,
                DriverName = getTruckDetails.TmsTruckEntry.TmsDriverRegistration?.FirstName + " " + getTruckDetails.TmsTruckEntry.TmsDriverRegistration?.LastName ?? "N/A",
                ExitDate = getTruckDetails.DateExit,
                TruckEntryId = getTruckDetails.TmsTruckEntryId.Value,
                AssignedContainers = containerViewModels,
                ContainerCondition = containerConditionsViewModels,
            };

            return View("SearchReceiveTruck",vm);
        }
        
        
        [Authorize(Policy = "ReceiveTMSTruckPolicy")]
        public async Task<IActionResult> ContainerCondition(Guid TruckEntryId)
        {
            ViewBag.TruckEntryId = TruckEntryId;
            ViewBag.Containers = await _context.TmsContainerAssignments
                .Where(c => c.TmsTruckEntryId == TruckEntryId)
                .ToListAsync();
            ViewBag.Conditions = await _context.conditionalTypes
                .Where(c => c.IsDeleted == false)
                .ToListAsync();

            return View();
        }

        [Authorize(Policy = "ReceiveTMSTruckPolicy")]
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
                var getInterchangeNo =await _context.TmsExitTrucks.Where(i=>i.TmsTruckEntryId==submission.TruckId).Select(i => i.InterchangeNo).FirstOrDefaultAsync();
                var userId = _dataHelper.GetLoggedInuser();
                var now = DateTime.UtcNow;

                foreach (var item in submission.ContainerData)
                {
                    if (!await _context.TmsReceivedContainerConditions.AnyAsync(c =>
                            c.TmsContainerAssignmentId == item.TmsContainerAssignmentId &&
                            c.conditionTypeID == item.conditionTypeID &&
                            c.damagePart == item.damagePart))
                    {
                        /*var truckEntryId =await _context.TmsContainerAssignments
                            .Where(i => i.Id == item.TmsContainerAssignmentId).Select(i=>i.TmsTruckEntryId).FirstOrDefaultAsync();;
                        var getInterchangeNo =await _context.TmsExitTrucks.Where(i=>i.TmsTruckEntryId==truckEntryId).Select(i => i.InterchangeNo).FirstOrDefaultAsync();*/
                        
                        _context.TmsReceivedContainerConditions.Add(new TmsReceivedContainerCondition
                        {
                            TmsContainerAssignmentId = item.TmsContainerAssignmentId,
                            conditionTypeID = item.conditionTypeID,
                            damagePart = item.damagePart,
                            DamageDescription = item.DamageDescription,
                            Severity = item.Severity,
                            AddedBy = userId,
                            DateAdded = now,
                            IsDeleted = false,
                            InterchangeNo = getInterchangeNo
                        });
                    }
                }

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    redirectUrl = Url.Action("InterchangeFromCondition", new
                    {
                        InterchangeNo = getInterchangeNo,
                    })
                });
               // return RedirectToAction("SearchReceiveTruck", new { SearchInterchangeNo = InterchangeNo });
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

        [Authorize(Policy = "ReceiveTMSTruckPolicy")]
        public IActionResult InterchangeFromCondition(string InterchangeNo)
        {

            if (InterchangeNo == null)
            {
                return RedirectToAction("SearchReceiveTruck"); // fallback
            }

         /*   var searchModel = new TmsInterchangeNoSearch
            {
                SearchInterchangeNo = InterchangeNo
            };*/

         return RedirectToAction("SearchReceiveTruckFromCondition", new { SearchInterchangeNo = InterchangeNo });

        }
        
        [Authorize(Policy = "ReceiveTMSTruckPolicy")]
        [HttpPost]
        public async Task<IActionResult> ConfirmReceived(Guid TruckEntryId, string InterchangeNo)
        {
            var interchange = await _context.TmsInterchanges
                .FirstOrDefaultAsync(i => i.TmsTruckEntryId == TruckEntryId && i.InterchangeNo == InterchangeNo);

            if (interchange == null)
            {
                TempData["ErrorMessage"] = "Interchange not found";
                return RedirectToAction("SearchReceiveTruck");
            }

            if (interchange.IsReceived)
            {
                TempData["ErrorMessage"] = "Truck has already been confirmed as received.";
                return RedirectToAction("SearchReceiveTruck");
            }

            var userId = _userManager.GetUserId(User);

            interchange.IsReceived = true;
            interchange.ReceivedDate = DateTime.UtcNow;
            interchange.ReceivedByUserId = userId;

            _context.TmsInterchanges.Update(interchange);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Truck successfully confirmed as received.";
            return RedirectToAction("SearchReceiveTruck");
        }



        #endregion
    }
}