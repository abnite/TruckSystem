using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.UnitOfWork;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiBaseController : ControllerBase
{
    protected readonly IUnitOfWork UnitOfWork;

    protected ApiBaseController(IUnitOfWork unitOfWork)
    {
        UnitOfWork = unitOfWork;
    }

    protected IActionResult OkResponse<T>(T data, string? message = null) =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected IActionResult CreatedResponse<T>(T data, string? message = null) =>
        StatusCode(201, ApiResponse<T>.Ok(data, message));

    protected IActionResult NoContentResponse() => NoContent();

    protected IActionResult NotFoundResponse(string message) =>
        NotFound(ApiResponse.Fail(message));

    protected IActionResult BadRequestResponse(string message) =>
        BadRequest(ApiResponse.Fail(message));
}
