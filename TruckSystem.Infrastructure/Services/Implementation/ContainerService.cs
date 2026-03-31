using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Containers;
using TruckSystem.Application.Identity;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.ViewModels;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class ContainerService : IContainerService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ContainerService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<ContainerDetailDto>> GetContainersAsync(ContainerListRequest request, CancellationToken ct = default)
    {
        var query = _context.ContainerDetails.Include(x => x.Unit).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.ContainerNo))
            query = query.Where(x => x.ContainerNo.Contains(request.ContainerNo));
        if (!string.IsNullOrWhiteSpace(request.Size))
            query = query.Where(x => x.Size == request.Size);
        if (request.UnitId.HasValue)
            query = query.Where(x => x.UnitId == request.UnitId.Value);
        if (request.DateFrom.HasValue)
            query = query.Where(x => x.DateArrival >= request.DateFrom.Value);
        if (request.DateTo.HasValue)
            query = query.Where(x => x.DateArrival <= request.DateTo.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.DateArrival)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new ContainerDetailDto(
                x.ContainerId, x.ContainerNo, x.Size, x.DateArrival,
                x.UnitId, x.Unit != null ? x.Unit.UnitName : "",
                x.IsDeleted, x.DateCreated))
            .ToListAsync(ct);

        return new PagedResult<ContainerDetailDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<ContainerDetailDto?> GetContainerByIdAsync(int id, CancellationToken ct = default) =>
        await _context.ContainerDetails.Include(x => x.Unit)
            .Where(x => x.ContainerId == id)
            .Select(x => new ContainerDetailDto(x.ContainerId, x.ContainerNo, x.Size, x.DateArrival,
                x.UnitId, x.Unit != null ? x.Unit.UnitName : "", x.IsDeleted, x.DateCreated))
            .FirstOrDefaultAsync(ct);

    public async Task<ContainerDetailDto?> GetContainerByNoAsync(string containerNo, CancellationToken ct = default) =>
        await _context.ContainerDetails.Include(x => x.Unit)
            .Where(x => x.ContainerNo == containerNo.ToUpper())
            .Select(x => new ContainerDetailDto(x.ContainerId, x.ContainerNo, x.Size, x.DateArrival,
                x.UnitId, x.Unit != null ? x.Unit.UnitName : "", x.IsDeleted, x.DateCreated))
            .FirstOrDefaultAsync(ct);

    public async Task<ContainerDetailDto> CreateContainerAsync(CreateContainerDetailRequest request, CancellationToken ct = default)
    {
        var container = new ContainerDetail
        {
            ContainerNo = request.ContainerNo.Trim().ToUpper(),
            Size = request.Size,
            DateArrival = request.DateArrival,
            UnitId = request.UnitId,
            ConId = request.ConId
        };
        _context.ContainerDetails.Add(container);
        await _context.SaveChangesAsync(ct);
        return (await GetContainerByIdAsync(container.ContainerId, ct))!;
    }

    public async Task<ContainerDetailDto> UpdateContainerAsync(UpdateContainerDetailRequest request, CancellationToken ct = default)
    {
        var container = await _context.ContainerDetails.FindAsync(new object[] { request.ContainerId }, ct)
            ?? throw new KeyNotFoundException($"Container {request.ContainerId} not found.");

        container.ContainerNo = request.ContainerNo.Trim().ToUpper();
        container.Size = request.Size;
        container.DateArrival = request.DateArrival;

        await _context.SaveChangesAsync(ct);
        return (await GetContainerByIdAsync(container.ContainerId, ct))!;
    }

    public async Task DeleteContainerAsync(int id, string deleteReason, CancellationToken ct = default)
    {
        var container = await _context.ContainerDetails.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"Container {id} not found.");

        container.IsDeleted = true;
        container.DateDeleted = DateTime.UtcNow;
        container.DeletedBy = _currentUser.UserName;
        container.DeleteReason = deleteReason;

        await _context.SaveChangesAsync(ct);
    }

    public async Task<ContainerAssignmentDto> AssignContainerToTruckAsync(CreateContainerAssignmentRequest request, CancellationToken ct = default)
    {
        var container = await _context.ContainerDetails.FindAsync(new object[] { request.ContainerId }, ct)
            ?? throw new KeyNotFoundException($"Container {request.ContainerId} not found.");
        var entry = await _context.TruckEntries.FindAsync(new object[] { request.TruckEntryId }, ct)
            ?? throw new KeyNotFoundException($"TruckEntry {request.TruckEntryId} not found.");

        var assignment = new ContainerAssignment
        {
            ContainerId = request.ContainerId,
            TruckEntryId = request.TruckEntryId,
            ContainerLoadingStatus = request.ContainerLoadingStatus,
            DateLoaded = request.DateLoaded
        };
        _context.ContainerAssignments.Add(assignment);
        await _context.SaveChangesAsync(ct);

        return new ContainerAssignmentDto(assignment.AssignmentId, assignment.ContainerId,
            container.ContainerNo, assignment.TruckEntryId,
            entry.TruckRegister?.TruckNo ?? "",
            assignment.ContainerLoadingStatus, assignment.DateLoaded);
    }

    public async Task<ContainerAssignmentDto> UpdateAssignmentStatusAsync(UpdateContainerAssignmentStatusRequest request, CancellationToken ct = default)
    {
        var assignment = await _context.ContainerAssignments
            .Include(x => x.ContainerDetail)
            .Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .FirstOrDefaultAsync(x => x.AssignmentId == request.AssignmentId, ct)
            ?? throw new KeyNotFoundException($"Assignment {request.AssignmentId} not found.");

        assignment.ContainerLoadingStatus = request.ContainerLoadingStatus;
        await _context.SaveChangesAsync(ct);

        return new ContainerAssignmentDto(assignment.AssignmentId, assignment.ContainerId,
            assignment.ContainerDetail?.ContainerNo ?? "",
            assignment.TruckEntryId,
            assignment.TruckEntry?.TruckRegister?.TruckNo ?? "",
            assignment.ContainerLoadingStatus, assignment.DateLoaded);
    }

    public async Task<IEnumerable<ContainerAssignmentDto>> GetAssignmentsForTruckEntryAsync(int truckEntryId, CancellationToken ct = default) =>
        await _context.ContainerAssignments
            .Include(x => x.ContainerDetail)
            .Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Where(x => x.TruckEntryId == truckEntryId && !x.IsDeleted)
            .Select(x => new ContainerAssignmentDto(x.AssignmentId, x.ContainerId,
                x.ContainerDetail != null ? x.ContainerDetail.ContainerNo : "",
                x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.ContainerLoadingStatus, x.DateLoaded))
            .ToListAsync(ct);
}
