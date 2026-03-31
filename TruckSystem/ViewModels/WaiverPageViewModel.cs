using System;
using System.Collections.Generic;
using TruckSystem.Models;

namespace TruckSystem.ViewModels
{
    public class WaiverPageViewModel
    {
        public string TruckNo { get; set; }
        public List<TruckEntry> TruckDetails { get; set; } 
        public WaitingArea WaitingAreaDetails1 { get; set; }
        public List<WaitingArea> WaitingAreaDetails { get; set; }
        public List<Waiver> WaiverDetails { get; set; } 
        public List<DateTime> Holidays { get; set; } 
        public int UnitFreeDays { get; set; }
        public List<WaitingArea> TrucksAtWaitingArea { get; set; } 
    }
}