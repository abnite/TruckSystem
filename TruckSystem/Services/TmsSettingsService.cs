using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Interfaces;
using TruckSystem.Models;

namespace TruckSystem.Services
{
    public class TmsSettingsService : ITmsSettingsService
    {
        private readonly TruckDbContext _context;
        private readonly DataHelper _dataHelper;

        public TmsSettingsService(TruckDbContext context, DataHelper dataHelper)
        {
            _context = context;
            _dataHelper = dataHelper;
        }

        //TruckRegister
        public async Task<List<TmsTruckRegister>> GetAllTrucksAsync()
        {
            return await _context.TmsTruckRegisters.Where(i => i.IsDeleted == false).Include(t => t.Country)
                .ToListAsync();
        }

        public async Task<TmsTruckRegister> GetTruckByIdAsync(Guid id)
        {
            return await _context.TmsTruckRegisters.FindAsync(id);
        }
        
        public IQueryable<TmsTruckRegister> GetAllTrucksQueryable()
        {
            return _context.TmsTruckRegisters.Include(i=>i.Country).Where(t => t.IsDeleted==false).AsQueryable();
        }

        public async Task CreateTruckAsync(TmsTruckRegister truck)
        {
            truck.AddedBy = _dataHelper.GetLoggedInuser();
            var truckNoRaw = truck.TruckNo;
            var truckNo = new string(truckNoRaw.Where(char.IsLetterOrDigit).ToArray()).ToUpper();
            truck.TruckNo = truckNo;
            // Check if a truck with the same number already exists and is not deleted
            bool truckExists = await _context.TmsTruckRegisters
                .AnyAsync(t => t.TruckNo == truckNo && t.IsDeleted == false);

            if (truckExists)
            {
                throw new Exception("Truck with this number already exists.");
            }
            _context.TmsTruckRegisters.Add(truck);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTruckAsync(TmsTruckRegister truck)
        {
            var truckNoRaw = truck.TruckNo;
            var truckNo = new string(truckNoRaw.Where(char.IsLetterOrDigit).ToArray()).ToUpper();
            truck.TruckNo = truckNo;
            _context.TmsTruckRegisters.Update(truck);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTruckAsync(Guid id, string deleteReason)
        {
            var truck = await _context.TmsTruckRegisters.FindAsync(id);
            if (truck != null)
            {
                truck.IsDeleted = true;
                truck.DateDeleted = DateTime.Now;
                truck.DeletedBy = _dataHelper.GetLoggedInuser();
                truck.DeleteReason = deleteReason;
                _context.TmsTruckRegisters.Update(truck);
                await _context.SaveChangesAsync();
            }
        }
        

        //DriverRegistration

        public async Task<List<TmsDriverRegistration>> GetAllDriversAsync()
        {
            return await _context.TmsDriverRegistrations.Where(i => i.IsDeleted == false).Include(t => t.Country)
                .ToListAsync();
        }
        
        public IQueryable<TmsDriverRegistration> GetAllDriversQueryable()
        {
            return _context.TmsDriverRegistrations.Include(i=>i.Country).Where(i => i.IsDeleted == false).Include(t => t.Country).AsQueryable();
        }
        public async Task<TmsDriverRegistration> GetDriverByIdAsync(Guid id)
        {
            return await _context.TmsDriverRegistrations.FindAsync(id);
        }

        public async Task CreateDriverAsync(TmsDriverRegistration driver)
        {
            var existingDriver = await _context.TmsDriverRegistrations
                .FirstOrDefaultAsync(d => d.LicenseNo == driver.LicenseNo);

            if (existingDriver != null)
            {
                // Driver already exists - handle accordingly
                throw new InvalidOperationException("Driver with this license number already exists.");
            }
            driver.AddedBy = _dataHelper.GetLoggedInuser();
            _context.TmsDriverRegistrations.Add(driver);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateDriverAsync(TmsDriverRegistration driver)
        {
            _context.TmsDriverRegistrations.Update(driver);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteDriverAsync(Guid id, string deleteReason)
        {
            var driver = await _context.TmsDriverRegistrations.FindAsync(id);
            if (driver != null)
            {
                driver.IsDeleted = true;
                driver.DateDeleted = DateTime.Now;
                driver.DeletedBy = _dataHelper.GetLoggedInuser();
                driver.DeleteReason = deleteReason;
                _context.TmsDriverRegistrations.Update(driver);
                await _context.SaveChangesAsync();
            }

        }
    }
}