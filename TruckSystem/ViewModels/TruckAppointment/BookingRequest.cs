using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.ViewModels.TruckAppointment
{
    public class BookingRequest
    {
        [Required]
        public string InvoiceNumber { get; set; }

        [Required]
        public Guid SlotId { get; set; }

        [Required, EmailAddress]
        public string EmailAddress { get; set; }
        public string CustomerName{ get; set; }

        public bool SendSMS { get; set; }

        [Required]
        public List<TruckBooking> Trucks { get; set; } = new List<TruckBooking>();
    }

    public class TruckBooking
    {
        [Required]
        public string TruckId { get; set; }

        [Required]
        public string DriverName { get; set; }

        [Required]
        public string DriverContact { get; set; }

        public List<string> ContainerNumbers { get; set; } = new List<string>();
    }
}