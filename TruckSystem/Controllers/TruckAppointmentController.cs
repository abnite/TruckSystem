using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using QRCoder;
using TruckSystem.Data;
using TruckSystem.Interfaces;
using TruckSystem.Models.Appointments;
using TruckSystem.Services;
using TruckSystem.ViewModels.Dtos;
using TruckSystem.ViewModels.TruckAppointment;

namespace TruckSystem.Controllers
{
    public class TruckAppointmentController : Controller
    {
        private readonly IConbisService _conbisService;
        private readonly TruckDbContext _context;
        private readonly AppointmentService _appointmentService;
        private readonly ILogger<TruckAppointmentController> _logger;

        public TruckAppointmentController(IConbisService conbisService, ILogger<TruckAppointmentController> logger, AppointmentService appointmentService,TruckDbContext context)
        {
            _conbisService = conbisService;
            _logger = logger;
            _appointmentService = appointmentService;
            _context = context;
        }

        // GET
        public IActionResult Index()
        {
            return View("InvoiceSearch");
        }

        [HttpGet]
        public IActionResult InvoiceSearch()
        {
            return View(new InvoiceSearchViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> InvoiceSearch(InvoiceSearchViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var invoiceDetails = await _conbisService.GetInvoiceDetailsAsync(model.InvoiceNumber);

                if (invoiceDetails == null)
                {
                    ModelState.AddModelError("", "Invoice not found. Please check the number and try again.");
                    return View(model);
                }

                model.InvoiceDetails = new InvoiceDetailsDto
                {
                    InvoiceNumber = invoiceDetails.InvoiceNumber,
                    CustomerName = invoiceDetails.CustomerName,
                    InvoiceDate = invoiceDetails.InvoiceDate,
                    PaymentStatus = invoiceDetails.PaymentStatus,
                    DeliveryOrderNumber = invoiceDetails.DeliveryOrderNumber,
                    DeliveryTerminal = invoiceDetails.DeliveryTerminal,
                    Amount = invoiceDetails.TotalAmount,
                    BLNo = invoiceDetails.BLNo,
                    ScheduleDate = invoiceDetails.ScheduleDate,

                    Containers = invoiceDetails.Containers.Select(c => new ContainerDto
                    {
                        ContainerNumber = c.ContainerNumber,
                        Size = c.Size,
                        IsScheduled = c.IsScheduled
                    }).ToList()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching for invoice {InvoiceNumber}", model.InvoiceNumber);
                ModelState.AddModelError("", "An error occurred while processing your request. Please try again.");
                return View(model);
            }
        }

      /*  [HttpGet]
        public async Task<IActionResult> SelectSlot(string invoiceNumber)
        {
            try
            {
                // Retrieve invoice details
                var invoiceDetails = await _conbisService.GetInvoiceDetailsAsync(invoiceNumber);
                if (invoiceDetails == null)
                {
                    TempData["ErrorMessage"] = "Invoice details not found";
                    return RedirectToAction("InvoiceSearch");
                }

                // Parse scheduled date
                DateTime scheduleDate;
                if (!DateTime.TryParse(invoiceDetails.ScheduleDate, out scheduleDate))
                {
                    TempData["ErrorMessage"] = "Invalid schedule date format";
                    return RedirectToAction("InvoiceSearch");
                }

                // Get terminal from invoice
                var terminal = invoiceDetails.DeliveryTerminal;
                if (string.IsNullOrWhiteSpace(terminal))
                {
                    TempData["ErrorMessage"] = "Terminal not specified in invoice";
                    return RedirectToAction("InvoiceSearch");
                }

                terminal = "Devanning";

                // Get available slots for scheduled date and terminal
                var availableSlots = await _appointmentService.GetAvailableSlotsAsync(scheduleDate, terminal);

                // Get customer's registered trucks
                //var customerId = invoiceDetails.CustomerId; // Assuming CustomerId is available
                var customerTrucks = await _appointmentService.GetCustomerTrucksAsync();
                
                // Get containers for the invoice
                var containers = invoiceDetails.Containers.Select(c => new ContainerViewModel
                {
                    //Id = c.ContainerId, // Add this property to your ContainerDetail class
                    Number = c.ContainerNumber,
                    Size = c.Size
                }).ToList();

                // Create view model
                var viewModel = new SlotSelectionViewModel
                {
                    InvoiceNumber = invoiceNumber,
                    ScheduleDate = scheduleDate.ToString("dd MMMM yyyy"),
                    Terminal = terminal,
                    AvailableSlots = availableSlots.Select(s => new SlotViewModel
                    {
                        Id = s.Id,
                        StartTime = s.StartTime.ToString(@"hh\:mm"),
                        EndTime = s.EndTime.ToString(@"hh\:mm"),
                        AvailableCapacity = s.AvailableCapacity,
                        MaxCapacity = s.MaxCapacity,
                        Status = GetSlotStatus(s.AvailableCapacity, s.MaxCapacity)
                    }).ToList(),
                    CustomerTrucks = customerTrucks.Select(t => new TruckViewModel
                    {
                        Id = t.TruckNo,
                        LicensePlate = t.TruckNo,
                       
                    }).ToList(),
                    Containers = containers
                };

                // Store data for booking
                HttpContext.Session.SetString("InvoiceDetails", JsonConvert.SerializeObject(invoiceDetails));
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading slot selection for invoice {InvoiceNumber}", invoiceNumber);
                TempData["ErrorMessage"] = "An error occurred while loading available slots";
                return RedirectToAction("InvoiceSearch");
            }
        }*/
      
      // In controller action
 [HttpGet]
public async Task<IActionResult> SelectSlot(string invoiceNumber, int page = 1, string search = "")
{
    try
    {
        // 1. Retrieve invoice details
        var invoiceDetails = await _conbisService.GetInvoiceDetailsAsync(invoiceNumber);
        if (invoiceDetails == null)
        {
            TempData["ErrorMessage"] = "Invoice details not found";
            return RedirectToAction("InvoiceSearch");
        }

        // 2. Parse scheduled date
        if (!DateTime.TryParse(invoiceDetails.ScheduleDate, out DateTime scheduleDate))
        {
            TempData["ErrorMessage"] = "Invalid schedule date format";
            return RedirectToAction("InvoiceSearch");
        }

        // 3. Get terminal from invoice
        var terminal = invoiceDetails.DeliveryTerminal;
        var AgencyName = invoiceDetails.CustomerName;
        if (string.IsNullOrWhiteSpace(terminal))
        {
            TempData["ErrorMessage"] = "Terminal not specified in invoice";
            return RedirectToAction("InvoiceSearch");
        }
        terminal = "Devanning";

        // 4. Get available slots
        var availableSlots = await _appointmentService.GetAvailableSlotsAsync(scheduleDate, terminal);

        // 5. Get containers for the invoice
        var containers = invoiceDetails.Containers.Select(c => new ContainerViewModel
        {
            Number = c.ContainerNumber,
            Size = c.Size
        }).ToList();

        // 6. Get customer's trucks with pagination and search
        const int pageSize = 10;
        var trucksQuery = _context.TruckRegisters.AsQueryable(); // Or use repository/service
        
        // Apply search filter
        if (!string.IsNullOrEmpty(search))
        {
            trucksQuery = trucksQuery.Where(t => 
                t.TruckNo.Contains(search));
        }

        // Get total count BEFORE pagination
        int totalTrucks = await trucksQuery.CountAsync();
        
        // Apply pagination
        var availableTrucks = await trucksQuery
            .OrderBy(t => t.TruckNo)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TruckViewModel
            {
                Id = t.TruckNo,
                LicensePlate = t.TruckNo,
            })
            .ToListAsync();

        // 7. Initialize truck selections with at least one truck
        var truckSelections = new List<TruckViewModel>();
        if (availableTrucks.Any())
        {
            // Add one initial truck selection
            truckSelections.Add(new TruckViewModel());
        }
     
        // 8. Create view model
        var viewModel = new SlotSelectionViewModel
        {
            InvoiceNumber = invoiceNumber,
            ScheduleDate = scheduleDate.ToString("dd MMMM yyyy"),
            Terminal = terminal,
            CustomerName = AgencyName,
            AvailableSlots = availableSlots.Select(s => new SlotViewModel
            {
                Id = s.Id,
                StartTime = s.StartTime.ToString(@"hh\:mm"),
                EndTime = s.EndTime.ToString(@"hh\:mm"),
                AvailableCapacity = s.AvailableCapacity,
                MaxCapacity = s.MaxCapacity,
                Status = GetSlotStatus(s.AvailableCapacity, s.MaxCapacity)
            }).ToList(),
            Containers = containers,
            AvailableTrucks = availableTrucks,
            TruckSelections = truckSelections,
            
            // Pagination properties
            TotalTrucks = totalTrucks,
            CurrentPage = page,
            PageSize = pageSize,
            SearchTerm = search
        };

        // 9. Store data for booking
        HttpContext.Session.SetString("InvoiceDetails", JsonConvert.SerializeObject(invoiceDetails));
        
        return View(viewModel);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error loading slot selection for invoice {InvoiceNumber}", invoiceNumber);
        TempData["ErrorMessage"] = "An error occurred while loading available slots";
        return RedirectToAction("InvoiceSearch");
    }
}

        /*[HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookAppointment(BookingRequest request)
        {
            try
            {
                // Validate input
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Please fill all required fields";
                    return RedirectToAction("SelectSlot", new { invoiceNumber = request.InvoiceNumber });
                }

                // Retrieve invoice details from session
                var invoiceJson = HttpContext.Session.GetString("InvoiceDetails");
                if (string.IsNullOrEmpty(invoiceJson))
                {
                    TempData["ErrorMessage"] = "Session expired. Please start over";
                    return RedirectToAction("InvoiceSearch");
                }

                var invoiceDetails = JsonConvert.DeserializeObject<InvoiceDetails>(invoiceJson);

                // Create appointment
                var result = await _appointmentService.CreateAppointmentAsync(new AppointmentRequest
                {
                    InvoiceNumber = request.InvoiceNumber,
                    SlotId = request.SlotId,
                    TruckId = request.TruckId,
                    ContainerNumbers = invoiceDetails.Containers
                        .Where(c => c.IsScheduled == 1) // Using integer status
                        .Select(c => c.ContainerNumber)
                        .ToList()
                });

                if (!result.Success)
                {
                    TempData["ErrorMessage"] = result.Message;
                    return RedirectToAction("SelectSlot", new { invoiceNumber = request.InvoiceNumber });
                }

                // Redirect to confirmation
                TempData["AppointmentId"] = result.AppointmentId;
                return RedirectToAction("Confirmation");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error booking appointment for invoice {InvoiceNumber}", request.InvoiceNumber);
                TempData["ErrorMessage"] = "An unexpected error occurred during booking";
                return RedirectToAction("SelectSlot", new { invoiceNumber = request.InvoiceNumber });
            }
        }
        */
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookAppointment(BookingRequest request)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill all required fields";
                return RedirectToAction("SelectSlot", new { invoiceNumber = request.InvoiceNumber });
            }

            var invoiceJson = HttpContext.Session.GetString("InvoiceDetails");
            if (string.IsNullOrEmpty(invoiceJson))
            {
                TempData["ErrorMessage"] = "Session expired. Please start over";
                return RedirectToAction("InvoiceSearch");
            }

            var invoiceDetails = JsonConvert.DeserializeObject<InvoiceDetails>(invoiceJson);

            // Build up your appointment request with *all* trucks:
            var appointmentReq = new AppointmentRequest
            {
                InvoiceNumber   = request.InvoiceNumber,
                SlotId          = request.SlotId,
                AgencyName = request.CustomerName,
                EmailAddress    = request.EmailAddress,
                SendSMS         = request.SendSMS,
                Trucks          = request.Trucks.Select(tb => new AppointmentTruck
                {
                    TruckId           = tb.TruckId,
                    DriverName        = tb.DriverName,
                    DriverContact     = tb.DriverContact,
                    ContainerNumbers  = tb.ContainerNumbers
                }).ToList()
            };

            var result = await _appointmentService.CreateAppointmentAsync(appointmentReq);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction("SelectSlot", new { invoiceNumber = request.InvoiceNumber });
            }

            TempData["AppointmentId"] = result.AppointmentId;
            return RedirectToAction("Confirmation");
        }


// Helper method to determine slot status
        private string GetSlotStatus(int available, int max)
        {
            var percentage = (double)available / max;
            if (percentage > 0.5) return "Available";
            if (percentage > 0.2) return "Limited";
            if (percentage > 0) return "Almost Full";
            return "Full";
        }

        [HttpGet]
        public async Task<IActionResult> Confirmation()
        {
            try
            {
                var appointmentReferenceNo = TempData["AppointmentId"].ToString();
                if (string.IsNullOrEmpty (appointmentReferenceNo))
                {
                    TempData["ErrorMessage"] = "Session expired. Please start over";
                    return RedirectToAction("InvoiceSearch");
                }

                var appointment = await _appointmentService.GetAppointmentsByReferenceAsync(appointmentReferenceNo);
                if (appointment == null || !appointment.Any())
                {
                    TempData["ErrorMessage"] = "Appointment not found";
                    return RedirectToAction("InvoiceSearch");
                }

                var viewModel = appointment.Select(a => new ConfirmationViewModel
                {
                    AppointmentId = a.Id,
                    ReferenceNumber = a.ReferenceNumber,
                    AppointmentDate = a.SlotDate.ToString("dd MMMM yyyy"),
                    TimeSlot = $"{a.StartTime} - {a.EndTime}",
                    Terminal = a.Terminal,
                    TruckLicense = a.TruckLicense,
                    DriverName = a.DriverName,
                    Containers = a.Containers,
                    QrCodeData = GenerateQrCode(a.ReferenceNumber)
                }).ToList();

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "Error loading appointment confirmation");
                TempData["ErrorMessage"] = "An error occurred while loading confirmation";
                return RedirectToAction("InvoiceSearch");
            }
        }

        private string GenerateQrCode(string referenceNumber)
        {
            try
            {
                // Create QR code generator
                QRCodeGenerator qrGenerator = new QRCodeGenerator();

                // Create QR code data
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(
                    referenceNumber,
                    QRCodeGenerator.ECCLevel.Q // Medium error correction
                );

                // Create PNG QR code
                PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);

                // Generate QR code image bytes
                byte[] qrCodeBytes = qrCode.GetGraphic(20); // 20 pixels per module

                // Convert to base64 for embedding in HTML
                return "data:image/png;base64," + Convert.ToBase64String(qrCodeBytes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating QR code for reference {ReferenceNumber}", referenceNumber);
                return string.Empty; // Return empty string on failure
            }
        }

    }
}