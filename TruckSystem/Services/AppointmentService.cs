using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TruckSystem.Conbis;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.Models.Appointments;
using TruckSystem.ViewModels.Dtos;
using TruckSystem.ViewModels.TruckAppointment;

namespace TruckSystem.Services
{
    public class AppointmentService
    {
        private readonly TruckDbContext _truckDbContext;
        private readonly ConbisproContext _conbisproContext;
        private readonly ILogger<AppointmentService> _logger;

        public AppointmentService(TruckDbContext truckDbContext, ConbisproContext conbisproContext, ILogger<AppointmentService> logger)
        {
            _truckDbContext = truckDbContext;
            _conbisproContext = conbisproContext;
            _logger = logger;
        }

        public async Task<List<SlotDto>> GetAvailableSlotsAsync(DateTime date, string terminal)
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);
        
            return await _truckDbContext.AppointmentSlots
                .Where(s => s.SlotDate >= startDate && 
                            s.SlotDate < endDate &&
                            s.TerminalLocation == terminal &&
                            s.IsActive)
                .Select(s => new SlotDto
                {
                    Id = s.Id,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    MaxCapacity = s.MaxTrucks,
                    AvailableCapacity = s.MaxTrucks - s.Appointments.Count(a => a.Status != "Cancelled")
                })
                .ToListAsync();
        }

       /* public async Task<AppointmentResult> CreateAppointmentAsync(AppointmentRequest request)
    {
        using (var transaction = _truckDbContext.Database.BeginTransaction())
        {
            try
            {
                // Get slot with current bookings
                var slot = await _truckDbContext.AppointmentSlots
                    .Include(s => s.Appointments)
                    .FirstOrDefaultAsync(s => s.Id == request.SlotId);
                
                if (slot == null)
                    return new AppointmentResult(false, "Invalid time slot selected");
                
                // Check availability
                var bookedCount = slot.Appointments.Count(a => a.Status != "Cancelled");
                if (bookedCount >= slot.MaxTrucks)
                    return new AppointmentResult(false, "This time slot is now fully booked");
                
                // Get truck details
                var truck = await _truckDbContext.Trucks.FindAsync(request.TruckId);
                if (truck == null)
                    return new AppointmentResult(false, "Selected truck not found");
                
                // Create appointment
                var appointment = new TruckAppointment
                {
                    AppointmentSlotId = request.SlotId,
                  //  Id = request.TruckId,
                    ConbisInvoiceId = request.InvoiceNumber,
                    Status = "Scheduled",
                    DateAdded = DateTime.UtcNow,
                    ReferenceNumber = GenerateReferenceNumber()
                };
                
                _truckDbContext.TruckAppointments.Add(appointment);
                await _truckDbContext.SaveChangesAsync();
                
                // Add containers
                foreach (var containerNumber in request.ContainerNumbers)
                {
                    _truckDbContext.AppointmentContainers.Add(new AppointmentContainer
                    {
                        AppointmentId = appointment.Id,
                        ContainerNo = containerNumber
                    });
                }
                
                await _truckDbContext.SaveChangesAsync();
                transaction.Commit();
                
                return new AppointmentResult(true, "Appointment booked successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Error creating appointment");
                return new AppointmentResult(false, "An error occurred while booking your appointment");
            }
        }
    }*/
       
       public async Task<AppointmentResult> CreateAppointmentAsync(AppointmentRequest request)
{
    // Use the synchronous BeginTransaction() so we don't need C# 8 await‐using
    using (var transaction = _truckDbContext.Database.BeginTransaction())
    {
        try
        {
            // 1) Load the slot with its current appointments
            var slot = await _truckDbContext.AppointmentSlots
                .Include(s => s.Appointments)
                .FirstOrDefaultAsync(s => s.Id == request.SlotId);

            if (slot == null)
                return new AppointmentResult(false, "Invalid time slot selected");

            // 2) Check there’s room for all requested trucks
            var alreadyBooked = slot.Appointments.Count(a => a.Status != "Cancelled");
            if (alreadyBooked + request.Trucks.Count > slot.MaxTrucks)
                return new AppointmentResult(false,
                    "Not enough availability in the selected time slot for all your trucks.");

            var getReferenceNo=GenerateReferenceNumber();
            // 3) Create one appointment per truck
            foreach (var tb in request.Trucks)
            {
                // Verify the truck exists
             /*   var truckEntity = await _truckDbContext.Trucks.Where(i=>i.TruckNo==tb.TruckId).FirstOrDefaultAsync();
                if (truckEntity == null)
                    return new AppointmentResult(false,
                        $"Truck with ID '{tb.TruckId}' was not found.");*/

                // Create the appointment
                var appointment = new TruckAppointment
                {
                    AppointmentSlotId = request.SlotId,
                    TruckLicense      = tb.TruckId,
                    ConbisInvoiceId   = request.InvoiceNumber,
                    DriverName        = tb.DriverName,
                    DriverContact     = tb.DriverContact,
                    Status            = "Scheduled",
                    DateAdded         = DateTime.UtcNow,
                    AgencyEmail = request.EmailAddress,
                    AgencyName = request.AgencyName,
                    ReferenceNumber   = getReferenceNo
                };

                _truckDbContext.TruckAppointments.Add(appointment);
                await _truckDbContext.SaveChangesAsync();

                // Attach containers to this appointment
                foreach (var containerNo in tb.ContainerNumbers)
                {
                    _truckDbContext.AppointmentContainers.Add(new AppointmentContainer
                    {
                        AppointmentId = appointment.Id,
                        ContainerNo   = containerNo
                    });
                }

                await _truckDbContext.SaveChangesAsync();
            }

            // 4) Commit everything
            transaction.Commit();
            return new AppointmentResult(true, "Appointment(s) booked successfully",getReferenceNo);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.LogError(ex, "Error creating appointment");
            return new AppointmentResult(false,
                "An unexpected error occurred while booking your appointment.");
        }
    }
}

        
        public async Task<List<TruckRegister>> GetCustomerTrucksAsync()
        {
            return await _truckDbContext.TruckRegisters
                .Where(t => t.IsDeleted == false).ToListAsync();
        }
        
        public async Task<AppointmentDetailsDto> GetAppointmentDetailsAsync(string appointReferenceNo)
        {
            return await _truckDbContext.TruckAppointments
                .Where(a => a.ReferenceNumber == appointReferenceNo)
                .Select(a => new AppointmentDetailsDto
                {
                    Id = a.Id,
                    ReferenceNumber = a.ReferenceNumber,
                    SlotDate = a.Slot.SlotDate,
                    StartTime = a.Slot.StartTime,
                    EndTime = a.Slot.EndTime,
                    Terminal = a.Slot.TerminalLocation,
                    TruckLicense = a.TruckLicense,
                    DriverName = a.DriverName,
                    Containers = a.Containers.Where(i=>i.AppointmentId==a.Id).Select(c => c.ContainerNo).ToList()
                })
                .FirstOrDefaultAsync();
        }
        
        public async Task<List<AppointmentDetailsDto>> GetAppointmentsByReferenceAsync(string referenceNo)
        {
            return await _truckDbContext.TruckAppointments
                .Where(a => a.ReferenceNumber == referenceNo)
                .Select(a => new AppointmentDetailsDto
                {
                    Id              = a.Id,
                    ReferenceNumber = a.ReferenceNumber,
                    SlotDate        = a.Slot.SlotDate,
                    StartTime       = a.Slot.StartTime,
                    EndTime         = a.Slot.EndTime,
                    Terminal        = a.Slot.TerminalLocation,
                    TruckLicense    = a.TruckLicense,
                    DriverName      = a.DriverName,
                    Containers      = a.Containers
                        .Where(c => c.AppointmentId == a.Id)
                        .Select(c => c.ContainerNo)
                        .ToList()
                })
                .ToListAsync();
        }

        
        private string GenerateReferenceNumber()
        {
            return "TAS-" + DateTime.Now.ToString("yyyyMMdd") + "-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
        }
    }
    
    public class AppointmentResult
    {
        public bool Success { get; }
        public string Message { get; }
        public string AppointmentId { get; }

        public AppointmentResult(bool success, string message, string appointmentId=null)
        {
            Success = success;
            Message = message;
            AppointmentId = appointmentId;
        }
    }
}