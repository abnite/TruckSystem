using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruckSystem.Data;
using TruckSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using TruckSystem.ApplicationClass;

namespace TruckSystem.Controllers
{
    [Authorize]
    public class TmsTruckAssignmentController : Controller
    {
        private readonly TruckDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly DataHelper _dataHelper;

        public TmsTruckAssignmentController(DataHelper dataHelper,
            TruckDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
            _dataHelper = dataHelper;
        }

        // GET: List all assignments
        /* public async Task<IActionResult> Index()
         {
             var assignments = await _context.TmsTruckDailyAssignments
                 .Include(a => a.TmsTruckRegister)
                 .Include(a => a.Unit)
                 .Include(a => a.AddedBy)
                 .OrderByDescending(a => a.AssignmentDate)
                 .ToListAsync();

             return View(assignments);
         }*/
        public async Task<IActionResult> Index(
            string filter = "today",
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string searchTerm = null,
            int pageIndex = 1,
            int pageSize = 20)
        {
            // Base query
            var query = _context.TmsTruckDailyAssignments
                .Include(a => a.TmsTruckRegister)
                .Include(a => a.Unit)
                .Include(a => a.AddedBy)
                .AsQueryable();

            // Apply date filters
            switch (filter.ToLower())
            {
                case "today":
                    var today = DateTime.Today;
                    query = query.Where(a => a.AssignmentDate.Date == today);
                    break;
                case "range" when fromDate.HasValue && toDate.HasValue:
                    query = query.Where(a => a.AssignmentDate.Date >= fromDate.Value.Date &&
                                             a.AssignmentDate.Date <= toDate.Value.Date);
                    break;
                case "all":
                    // No date filter
                    break;
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(a =>
                    a.TmsTruckRegister.TruckNo.Contains(searchTerm) ||
                    a.Unit.UnitName.Contains(searchTerm) ||
                    a.Status.ToString().Contains(searchTerm)
                );
            }

            // Order by assignment date (newest first)
            query = query.OrderByDescending(a => a.AssignmentDate);

            // Create paginated list
            var assignments = await PaginatedList<TmsTruckDailyAssignment>.CreateAsync(query, pageIndex, pageSize);

            // Pass filter parameters to view
            ViewBag.Filter = filter;
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            return View(assignments);
        }

        // GET: Assign truck form
        [Authorize(Policy = "AddTMSAssignTruckPolicy")]
        public async Task<IActionResult> Create()
        {
            var today = DateTime.Today;
            var now = DateTime.Now;
            ViewBag.Trucks = await _context.TmsTruckRegisters
                .Where(t => t.IsDeleted == false && t.IsAvailable)
                .Where(t =>
                    // No assignments at all today
                    !_context.TmsTruckDailyAssignments.Any(a =>
                        a.TmsTruckRegisterId == t.Id &&
                        a.AssignmentDate.Date == today) ||

                    // OR only has expired assignments today
                    (_context.TmsTruckDailyAssignments.Any(a =>
                         a.TmsTruckRegisterId == t.Id &&
                         a.AssignmentDate.Date == today &&
                         a.Status == AssignmentStatus.Expired) &&

                     // And no active assignments
                     !_context.TmsTruckDailyAssignments.Any(a =>
                         a.TmsTruckRegisterId == t.Id &&
                         a.AssignmentDate.Date == today &&
                         a.Status == AssignmentStatus.Active))
                )
                .OrderBy(t => t.TruckNo)
                .ToListAsync();

            ViewBag.Terminals = await _context.Units
                .Where(u => u.UnitName.Contains("Terminal"))
                .OrderBy(u => u.UnitName)
                .ToListAsync();

            return View();
        }

        // POST: Create assignment
        [Authorize(Policy = "AddTMSAssignTruckPolicy")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TmsTruckDailyAssignment assignment)
        {
            if (ModelState.IsValid)
            {
                // Check for existing assignment today
                var existing = await _context.TmsTruckDailyAssignments
                    .AnyAsync(a => a.TmsTruckRegisterId == assignment.TmsTruckRegisterId &&
                                   a.AssignmentDate.Date ==assignment.AssignmentDate.Date);

                if (existing)
                {
                    ModelState.AddModelError("", "This truck already has an assignment for today");
                }
                else
                {
                    assignment.AssignmentDate =assignment.AssignmentDate.Date;
                    assignment.ExpiryDate = assignment.AssignmentDate.Date.AddDays(1).AddSeconds(-1);
                    assignment.Status = AssignmentStatus.Active;
                    assignment.AddedBy = _dataHelper.GetLoggedInuser();

                    _context.Add(assignment);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Truck assigned successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }

            // Reload dropdowns if validation fails
            ViewBag.Trucks = await _context.TmsTruckRegisters
                .Where(t => t.IsDeleted == false && t.IsAvailable)
                .OrderBy(t => t.TruckNo)
                .ToListAsync();

            ViewBag.Terminals = await _context.Units
                .Where(u => u.UnitName.Contains("Terminal"))
                .OrderBy(u => u.UnitName)
                .ToListAsync();

            return View(assignment);
        }

        // GET: Today's assignments for terminal
        public async Task<IActionResult> TerminalAssignments1()
        {
            var userTerminalId = await GetUserTerminalId();

            if (userTerminalId == null)
            {
                return Unauthorized();
            }

            var assignments = await _context.TmsTruckDailyAssignments
                .Include(a => a.TmsTruckRegister)
                .Where(a => a.UnitId == userTerminalId &&
                            a.AssignmentDate.Date == DateTime.Today.Date &&
                            a.Status == AssignmentStatus.Active)
                .OrderBy(a => a.TmsTruckRegister.TruckNo)
                .Include(a => a.Unit)
                .ToListAsync();

            return View(assignments);
        }

        public async Task<IActionResult> TerminalAssignments(string searchString, int? pageNumber, int pageSize = 10)
        {
            var userTerminalId = await GetUserTerminalId();

            if (userTerminalId == null)
            {
                return Unauthorized();
            }
            
            bool isAdmin = User.IsInRole("Admin");

           /* var assignmentsQuery = _context.TmsTruckDailyAssignments
                .Include(a => a.TmsTruckRegister)
                .Include(a => a.Unit)
                .Where(a => a.UnitId == userTerminalId &&
                            a.AssignmentDate.Date == DateTime.Today.Date &&
                            a.Status == AssignmentStatus.Active)
                .OrderBy(a => a.TmsTruckRegister.TruckNo)
                .AsQueryable();*/
            
            var assignmentsQuery = _context.TmsTruckDailyAssignments
                .Include(a => a.TmsTruckRegister)
                .Include(a => a.Unit)
                .Where(a =>
                    a.AssignmentDate.Date == DateTime.Today.Date &&
                    a.Status == AssignmentStatus.Active);
            
            if (!isAdmin)
            {
                assignmentsQuery = assignmentsQuery.Where(a => a.UnitId == userTerminalId);
            }

            // Add search filter if searchString is provided
            if (!string.IsNullOrEmpty(searchString))
            {
                assignmentsQuery = assignmentsQuery.Where(a =>
                    a.TmsTruckRegister.TruckNo.Contains(searchString) ||
                    a.TmsTruckRegister.colour.Contains(searchString) ||
                    a.Unit.UnitName.Contains(searchString));
            }

            // Apply pagination
            var paginatedAssignments = await PaginatedList<TmsTruckDailyAssignment>.CreateAsync(
                assignmentsQuery.AsNoTracking(),
                pageNumber ?? 1,
                pageSize);

            return View(paginatedAssignments);
        }

        [Authorize(Policy = "AddTMSAssignTruckPolicy")]
        [HttpGet]
        public async Task<IActionResult> Reassign(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var assignment = await _context.TmsTruckDailyAssignments
                .Include(a => a.TmsTruckRegister)
                .Include(a => a.Unit)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (assignment == null)
            {
                return NotFound();
            }

            ViewBag.Terminals = await _context.Units
                .Where(u => u.UnitName.Contains("Terminal") &&
                            u.UnitID != assignment.UnitId) // Exclude current terminal
                .OrderBy(u => u.UnitName)
                .ToListAsync();

            return View(assignment);
        }

        [Authorize(Policy = "AddTMSAssignTruckPolicy")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reassign(Guid id, int newTerminalId)
        {
            var assignment = await _context.TmsTruckDailyAssignments.FindAsync(id);
            if (assignment == null)
            {
                return NotFound();
            }

            // Verify the new terminal exists
            var newTerminal = await _context.Units.FindAsync(newTerminalId);
            if (newTerminal == null)
            {
                ModelState.AddModelError("", "Selected terminal does not exist");
                return await Reassign(id); // Return to view with error
            }

            // Check if truck already assigned to new terminal today
            var existingAssignment = await _context.TmsTruckDailyAssignments
                .AnyAsync(a => a.TmsTruckRegisterId == assignment.TmsTruckRegisterId &&
                               a.UnitId == newTerminalId &&
                               a.AssignmentDate.Date == DateTime.Today.Date);

            if (existingAssignment)
            {
                ModelState.AddModelError("", "This truck is already assigned to the selected terminal today");
                return await Reassign(id); // Return to view with error
            }

            // Update the assignment
            assignment.UnitId = newTerminalId;
            //assignment.DateModified = DateTime.Now;
            //assignment.ModifiedBy = _dataHelper.GetLoggedInuser();

            _context.Update(assignment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Truck reassigned successfully!";
            return RedirectToAction(nameof(Index));
        }

        private async Task<int?> GetUserTerminalId()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.Location;
        }
    }
}