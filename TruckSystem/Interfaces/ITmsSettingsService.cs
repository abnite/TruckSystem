using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.ApplicationClass;
using TruckSystem.Models;

namespace TruckSystem.Interfaces
{
    public interface ITmsSettingsService
    {
        Task<List<TmsTruckRegister>> GetAllTrucksAsync();
        IQueryable<TmsTruckRegister> GetAllTrucksQueryable();
        Task<TmsTruckRegister> GetTruckByIdAsync(Guid id);
        Task CreateTruckAsync(TmsTruckRegister truck);
        Task UpdateTruckAsync(TmsTruckRegister truck);
        Task DeleteTruckAsync(Guid id,string deleteReason);
    
        Task<List<TmsDriverRegistration>> GetAllDriversAsync();
        IQueryable<TmsDriverRegistration> GetAllDriversQueryable();
        Task<TmsDriverRegistration> GetDriverByIdAsync(Guid id);
        Task CreateDriverAsync(TmsDriverRegistration driver);
        Task UpdateDriverAsync(TmsDriverRegistration driver);
        Task DeleteDriverAsync(Guid id, string deleteReason);


    }
}