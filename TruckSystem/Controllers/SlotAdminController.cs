using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TruckSystem.Data;
using TruckSystem.Interfaces;
using TruckSystem.Models;
using TruckSystem.Models.Appointments;
//using TruckSystem.ViewModels.TruckAppointment;
using TruckSystem.ViewModels.TruckAppointment.Admin;

namespace TruckSystem.Controllers
{
    public class SlotAdminController : Controller
    {
        private readonly TruckDbContext _context;
        private readonly ISlotGenerationService _slotService;

        public SlotAdminController(TruckDbContext context, ISlotGenerationService slotService)
        {
            _context = context;
            _slotService = slotService;
        }

        // GET: SlotAdmin
        public async Task<IActionResult> Index(DateTime? date, string terminal)
        {
            // Default to today if no date specified
            var selectedDate = date ?? DateTime.Today;

            var slots = await _context.AppointmentSlots
                .Where(s => s.SlotDate == selectedDate)
                .Include(s => s.Appointments)
                .OrderBy(s => s.StartTime)
                .ToListAsync();

            var terminals = await _context.Units.ToListAsync();

            var viewModel = new SlotIndexViewModel
            {
                SelectedDate = selectedDate,
                SelectedTerminal = terminal,
                Slots = slots.Select(s => new SlotViewModel
                {
                    Id = s.Id,
                    Date = s.SlotDate.ToString("dd MMM yyyy"),
                    StartTime = s.StartTime.ToString(@"hh\:mm"),
                    EndTime = s.EndTime.ToString(@"hh\:mm"),
                    Terminal = s.TerminalLocation,
                    MaxTrucks = s.MaxTrucks,
                    BookedTrucks = s.Appointments.Count(a => a.Status != "Cancelled"),
                    IsActive = s.IsActive
                }).ToList(),
                Terminals = terminals.Select(t => new SelectListItem
                {
                    Value = t.UnitName,
                    Text = t.UnitName
                }).ToList(),
                DateRange = new List<DateTime>
                {
                    DateTime.Today,
                    DateTime.Today.AddDays(1),
                    DateTime.Today.AddDays(2),
                    DateTime.Today.AddDays(3),
                    DateTime.Today.AddDays(4),
                    DateTime.Today.AddDays(5),
                    DateTime.Today.AddDays(6)
                }
            };

            return View(viewModel);
        }

        // GET: SlotAdmin/Configuration
        public async Task<IActionResult> Configuration()
        {
            var config = await _context.SlotConfigurations.FirstOrDefaultAsync();
            if (config == null)
            {
                config = new SlotConfiguration
                {
                    DayStartTime = TimeSpan.Zero,
                    DayEndTime = new TimeSpan(23, 59, 59),
                    SlotDurationMinutes = 120,
                    MaxTrucksPerSlot = 300,
                    DaysInAdvance = 14,
                    AutoGenerateEnabled = true
                };
                _context.SlotConfigurations.Add(config);
                await _context.SaveChangesAsync();
            }

            var terminals = await _context.Units.ToListAsync();

            var viewModel = new SlotConfigViewModel
            {
                Id = config.Id,
                DayStartTime = config.DayStartTime,
                DayEndTime = config.DayEndTime,
                SlotDurationMinutes = config.SlotDurationMinutes,
                MaxTrucksPerSlot = config.MaxTrucksPerSlot,
                DaysInAdvance = config.DaysInAdvance,
                AutoGenerateEnabled = config.AutoGenerateEnabled,
                TerminalLocations = config.TerminalLocations,
                AllTerminals = terminals.Select(t => new TerminalSelection
                {
                    Code = t.UnitName,
                    Name = t.UnitName,
                    Selected = config.TerminalLocationsArray.Contains(t.UnitName)
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: SlotAdmin/Configuration
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Configuration(SlotConfigViewModel model)
        {
            if (ModelState.IsValid)
            {
                var config = await _context.SlotConfigurations.FindAsync(model.Id);
                if (config == null)
                {
                    return NotFound();
                }

                config.DayStartTime = model.DayStartTime;
                config.DayEndTime = model.DayEndTime;
                config.SlotDurationMinutes = model.SlotDurationMinutes;
                config.MaxTrucksPerSlot = model.MaxTrucksPerSlot;
                config.DaysInAdvance = model.DaysInAdvance;
                config.AutoGenerateEnabled = model.AutoGenerateEnabled;
                config.TerminalLocations = string.Join(",", 
                    model.AllTerminals.Where(t => t.Selected).Select(t => t.Code));

                _context.Update(config);
                await _context.SaveChangesAsync();

                TempData["Message"] = "Slot configuration updated successfully!";
                return RedirectToAction(nameof(Configuration));
            }
            return View(model);
        }

        // GET: SlotAdmin/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var slot = await _context.AppointmentSlots.FindAsync(id);
            if (slot == null)
            {
                return NotFound();
            }

            var terminals = await _context.Units.ToListAsync();

            var viewModel = new SlotEditViewModel
            {
                Id = slot.Id,
                SlotDate = slot.SlotDate,
                StartTime = slot.StartTime,
                EndTime = slot.EndTime,
                Terminal = slot.TerminalLocation,
                MaxTrucks = slot.MaxTrucks,
                IsActive = slot.IsActive,
                Terminals = terminals.Select(t => new SelectListItem
                {
                    Value = t.UnitName,
                    Text = t.UnitName,
                    Selected = t.UnitName == slot.TerminalLocation
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: SlotAdmin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, SlotEditViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var slot = await _context.AppointmentSlots.FindAsync(id);
                if (slot == null)
                {
                    return NotFound();
                }

                slot.StartTime = model.StartTime;
                slot.EndTime = model.EndTime;
                slot.TerminalLocation = model.Terminal;
                slot.MaxTrucks = model.MaxTrucks;
                slot.IsActive = model.IsActive;

                try
                {
                    _context.Update(slot);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SlotExists(slot.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                
                TempData["Message"] = "Slot updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // POST: SlotAdmin/Generate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generate()
        {
            try
            {
                await _slotService.EnsureFutureSlotsExistAsync();
                TempData["Message"] = "Slots generated successfully for the next period!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error generating slots: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Index));
        }

        private bool SlotExists(Guid id)
        {
            return _context.AppointmentSlots.Any(e => e.Id == id);
        }
    }
}