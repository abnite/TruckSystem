using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.Reports;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize(Policy = "CanViewReports")]
public class ReportsController : ApiBaseController
{
    public ReportsController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard([FromQuery] int? unitId, CancellationToken ct)
        => OkResponse(await UnitOfWork.Reports.GetDashboardSummaryAsync(unitId, ct));

    [HttpGet("truck-entries")]
    public async Task<IActionResult> GetTruckEntryReport([FromQuery] TruckEntryReportRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Reports.GetTruckEntryReportAsync(request, ct));

    [HttpGet("exited-trucks")]
    public async Task<IActionResult> GetExitedTruckReport([FromQuery] ExitedTruckReportRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Reports.GetExitedTruckReportAsync(request, ct));
}
