using TruckSystem.Application.DTO.Reports;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IReportService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(int? unitId, CancellationToken ct = default);
    Task<PagedResult<TruckEntryReportDto>> GetTruckEntryReportAsync(TruckEntryReportRequest request, CancellationToken ct = default);
    Task<PagedResult<ExitedTruckReportDto>> GetExitedTruckReportAsync(ExitedTruckReportRequest request, CancellationToken ct = default);
}
