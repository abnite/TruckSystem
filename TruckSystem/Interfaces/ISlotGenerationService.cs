using System;
using System.Threading.Tasks;

namespace TruckSystem.Interfaces
{
    public interface ISlotGenerationService
    {

        Task EnsureFutureSlotsExistAsync();
        Task GenerateSlotsForPeriodAsync(DateTime startDate, DateTime endDate);
    }
}