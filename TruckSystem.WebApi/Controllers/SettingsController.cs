using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.Settings;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize]
public class SettingsController : ApiBaseController
{
    public SettingsController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    // ---- Units ----

    [HttpGet("units")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetUnits(CancellationToken ct)
        => OkResponse(await UnitOfWork.Settings.GetAllUnitsAsync(ct));

    [HttpGet("units/{id:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetUnitById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Settings.GetUnitByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Unit {id} not found.") : OkResponse(result);
    }

    [HttpPost("units")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> CreateUnit([FromBody] CreateUnitRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Settings.CreateUnitAsync(request, ct), "Unit created.");

    [HttpPut("units")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> UpdateUnit([FromBody] UpdateUnitRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Settings.UpdateUnitAsync(request, ct), "Unit updated.");

    [HttpDelete("units/{id:int}")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> DeleteUnit(int id, [FromQuery] string deleteReason, CancellationToken ct)
    {
        await UnitOfWork.Settings.DeleteUnitAsync(id, deleteReason, ct);
        return NoContentResponse();
    }

    // ---- Countries ----

    [HttpGet("countries")]
    public async Task<IActionResult> GetCountries(CancellationToken ct)
        => OkResponse(await UnitOfWork.Settings.GetAllCountriesAsync(ct));

    [HttpGet("countries/{id:int}")]
    public async Task<IActionResult> GetCountryById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Settings.GetCountryByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Country {id} not found.") : OkResponse(result);
    }

    [HttpPost("countries")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> CreateCountry([FromBody] CreateCountryRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Settings.CreateCountryAsync(request, ct), "Country created.");

    [HttpPut("countries")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> UpdateCountry([FromBody] UpdateCountryRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Settings.UpdateCountryAsync(request, ct), "Country updated.");

    [HttpDelete("countries/{id:int}")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> DeleteCountry(int id, [FromQuery] string deleteReason, CancellationToken ct)
    {
        await UnitOfWork.Settings.DeleteCountryAsync(id, deleteReason, ct);
        return NoContentResponse();
    }

    // ---- Public Holidays ----

    [HttpGet("public-holidays")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetPublicHolidays([FromQuery] int? year, CancellationToken ct)
        => OkResponse(await UnitOfWork.Settings.GetPublicHolidaysAsync(year, ct));

    [HttpPost("public-holidays")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> CreatePublicHoliday([FromBody] CreatePublicHolidayRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Settings.CreatePublicHolidayAsync(request, ct), "Public holiday created.");

    [HttpPut("public-holidays")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> UpdatePublicHoliday([FromBody] UpdatePublicHolidayRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Settings.UpdatePublicHolidayAsync(request, ct), "Public holiday updated.");

    [HttpDelete("public-holidays/{id:int}")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> DeletePublicHoliday(int id, CancellationToken ct)
    {
        await UnitOfWork.Settings.DeletePublicHolidayAsync(id, ct);
        return NoContentResponse();
    }
}
