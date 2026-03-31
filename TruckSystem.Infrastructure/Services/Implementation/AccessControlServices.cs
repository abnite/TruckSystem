using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.Identity;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.ViewModels;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Infrastructure.Services.Implementation;

// ============================================================
// Module Service
// ============================================================
public class ModuleService : IModuleService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ModuleService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context; _currentUser = currentUser;
    }

    public async Task<PagedResult<ModuleDto>> GetModulesAsync(int pageNumber, int pageSize, string? search, CancellationToken ct = default)
    {
        var query = _context.Modules.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.Code.Contains(search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(x => new ModuleDto(x.ModuleId, x.Code, x.Name, x.Description, x.IsActive, x.SortOrder))
            .ToListAsync(ct);
        return new PagedResult<ModuleDto> { Items = items, TotalCount = total, PageNumber = pageNumber, PageSize = pageSize };
    }

    public async Task<IEnumerable<ModuleDto>> GetAllActiveModulesAsync(CancellationToken ct = default) =>
        await _context.Modules.Where(x => x.IsActive)
            .OrderBy(x => x.SortOrder)
            .Select(x => new ModuleDto(x.ModuleId, x.Code, x.Name, x.Description, x.IsActive, x.SortOrder))
            .ToListAsync(ct);

    public async Task<ModuleDto?> GetModuleByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Modules.Where(x => x.ModuleId == id)
            .Select(x => new ModuleDto(x.ModuleId, x.Code, x.Name, x.Description, x.IsActive, x.SortOrder))
            .FirstOrDefaultAsync(ct);

    public async Task<ModuleWithComponentsDto?> GetModuleWithComponentsAsync(int id, CancellationToken ct = default)
    {
        var module = await _context.Modules
            .Include(x => x.ModuleComponents).ThenInclude(mc => mc.Component)
            .Where(x => x.ModuleId == id).FirstOrDefaultAsync(ct);
        if (module == null) return null;
        return new ModuleWithComponentsDto(module.ModuleId, module.Code, module.Name, module.Description, module.IsActive,
            module.ModuleComponents.Where(mc => mc.IsActive && !mc.IsDeleted)
                .Select(mc => new ComponentSummaryDto(mc.ComponentId, mc.Component!.Code, mc.Component.Name, mc.Component.Route)));
    }

    public async Task<ModuleDto> CreateModuleAsync(CreateModuleRequest request, CancellationToken ct = default)
    {
        var existing = await _context.Modules.IgnoreQueryFilters().AnyAsync(x => x.Code == request.Code.ToUpper(), ct);
        if (existing) throw new InvalidOperationException($"Module code '{request.Code}' already exists.");
        var module = new Module { Code = request.Code.ToUpper(), Name = request.Name, Description = request.Description, SortOrder = request.SortOrder };
        _context.Modules.Add(module);
        await _context.SaveChangesAsync(ct);
        return (await GetModuleByIdAsync(module.ModuleId, ct))!;
    }

    public async Task<ModuleDto> UpdateModuleAsync(UpdateModuleRequest request, CancellationToken ct = default)
    {
        var module = await _context.Modules.FindAsync(new object[] { request.ModuleId }, ct)
            ?? throw new KeyNotFoundException($"Module {request.ModuleId} not found.");
        module.Code = request.Code.ToUpper(); module.Name = request.Name;
        module.Description = request.Description; module.IsActive = request.IsActive; module.SortOrder = request.SortOrder;
        await _context.SaveChangesAsync(ct);
        return (await GetModuleByIdAsync(module.ModuleId, ct))!;
    }

    public async Task DeleteModuleAsync(int id, CancellationToken ct = default)
    {
        var module = await _context.Modules.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"Module {id} not found.");
        module.IsDeleted = true; module.DateDeleted = DateTime.UtcNow; module.DeletedBy = _currentUser.UserName;
        await _context.SaveChangesAsync(ct);
    }
}

// ============================================================
// Component Service
// ============================================================
public class ComponentService : IComponentService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ComponentService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context; _currentUser = currentUser;
    }

    public async Task<PagedResult<ComponentDto>> GetComponentsAsync(int pageNumber, int pageSize, string? search, CancellationToken ct = default)
    {
        var query = _context.Components.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search) || x.Code.Contains(search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(x => new ComponentDto(x.ComponentId, x.Code, x.Name, x.Description, x.Route, x.IsActive, x.SortOrder))
            .ToListAsync(ct);
        return new PagedResult<ComponentDto> { Items = items, TotalCount = total, PageNumber = pageNumber, PageSize = pageSize };
    }

    public async Task<IEnumerable<ComponentDto>> GetAllActiveComponentsAsync(CancellationToken ct = default) =>
        await _context.Components.Where(x => x.IsActive)
            .OrderBy(x => x.SortOrder)
            .Select(x => new ComponentDto(x.ComponentId, x.Code, x.Name, x.Description, x.Route, x.IsActive, x.SortOrder))
            .ToListAsync(ct);

    public async Task<ComponentDto?> GetComponentByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Components.Where(x => x.ComponentId == id)
            .Select(x => new ComponentDto(x.ComponentId, x.Code, x.Name, x.Description, x.Route, x.IsActive, x.SortOrder))
            .FirstOrDefaultAsync(ct);

    public async Task<ComponentDto> CreateComponentAsync(CreateComponentRequest request, CancellationToken ct = default)
    {
        var existing = await _context.Components.IgnoreQueryFilters().AnyAsync(x => x.Code == request.Code.ToUpper(), ct);
        if (existing) throw new InvalidOperationException($"Component code '{request.Code}' already exists.");
        var component = new Component { Code = request.Code.ToUpper(), Name = request.Name, Description = request.Description, Route = request.Route, SortOrder = request.SortOrder };
        _context.Components.Add(component);
        await _context.SaveChangesAsync(ct);
        return (await GetComponentByIdAsync(component.ComponentId, ct))!;
    }

    public async Task<ComponentDto> UpdateComponentAsync(UpdateComponentRequest request, CancellationToken ct = default)
    {
        var component = await _context.Components.FindAsync(new object[] { request.ComponentId }, ct)
            ?? throw new KeyNotFoundException($"Component {request.ComponentId} not found.");
        component.Code = request.Code.ToUpper(); component.Name = request.Name;
        component.Description = request.Description; component.Route = request.Route;
        component.IsActive = request.IsActive; component.SortOrder = request.SortOrder;
        await _context.SaveChangesAsync(ct);
        return (await GetComponentByIdAsync(component.ComponentId, ct))!;
    }

    public async Task DeleteComponentAsync(int id, CancellationToken ct = default)
    {
        var component = await _context.Components.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"Component {id} not found.");
        component.IsDeleted = true; component.DateDeleted = DateTime.UtcNow; component.DeletedBy = _currentUser.UserName;
        await _context.SaveChangesAsync(ct);
    }
}

// ============================================================
// Permission Service
// ============================================================
public class PermissionService : IPermissionService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public PermissionService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context; _currentUser = currentUser;
    }

    public async Task<PagedResult<PermissionDto>> GetPermissionsAsync(int pageNumber, int pageSize, string? search, CancellationToken ct = default)
    {
        var query = _context.Permissions.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search) || x.Code.Contains(search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Name)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(x => new PermissionDto(x.PermissionId, x.Code, x.Name, x.Description, x.IsActive))
            .ToListAsync(ct);
        return new PagedResult<PermissionDto> { Items = items, TotalCount = total, PageNumber = pageNumber, PageSize = pageSize };
    }

    public async Task<IEnumerable<PermissionDto>> GetAllActivePermissionsAsync(CancellationToken ct = default) =>
        await _context.Permissions.Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new PermissionDto(x.PermissionId, x.Code, x.Name, x.Description, x.IsActive))
            .ToListAsync(ct);

    public async Task<PermissionDto?> GetPermissionByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Permissions.Where(x => x.PermissionId == id)
            .Select(x => new PermissionDto(x.PermissionId, x.Code, x.Name, x.Description, x.IsActive))
            .FirstOrDefaultAsync(ct);

    public async Task<PermissionDto> CreatePermissionAsync(CreatePermissionRequest request, CancellationToken ct = default)
    {
        var existing = await _context.Permissions.IgnoreQueryFilters().AnyAsync(x => x.Code == request.Code.ToUpper(), ct);
        if (existing) throw new InvalidOperationException($"Permission code '{request.Code}' already exists.");
        var permission = new Permission { Code = request.Code.ToUpper(), Name = request.Name, Description = request.Description };
        _context.Permissions.Add(permission);
        await _context.SaveChangesAsync(ct);
        return (await GetPermissionByIdAsync(permission.PermissionId, ct))!;
    }

    public async Task<PermissionDto> UpdatePermissionAsync(UpdatePermissionRequest request, CancellationToken ct = default)
    {
        var permission = await _context.Permissions.FindAsync(new object[] { request.PermissionId }, ct)
            ?? throw new KeyNotFoundException($"Permission {request.PermissionId} not found.");
        permission.Code = request.Code.ToUpper(); permission.Name = request.Name;
        permission.Description = request.Description; permission.IsActive = request.IsActive;
        await _context.SaveChangesAsync(ct);
        return (await GetPermissionByIdAsync(permission.PermissionId, ct))!;
    }

    public async Task DeletePermissionAsync(int id, CancellationToken ct = default)
    {
        var permission = await _context.Permissions.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"Permission {id} not found.");
        permission.IsDeleted = true; permission.DateDeleted = DateTime.UtcNow; permission.DeletedBy = _currentUser.UserName;
        await _context.SaveChangesAsync(ct);
    }
}

// ============================================================
// ComponentPermission Service
// ============================================================
public class ComponentPermissionService : IComponentPermissionService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ComponentPermissionService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context; _currentUser = currentUser;
    }

    public async Task<PagedResult<ComponentPermissionDto>> GetComponentPermissionsAsync(int pageNumber, int pageSize, int? componentId, CancellationToken ct = default)
    {
        var query = _context.ComponentPermissions.Include(x => x.Component).Include(x => x.Permission).AsNoTracking();
        if (componentId.HasValue) query = query.Where(x => x.ComponentId == componentId.Value);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Component!.Name).ThenBy(x => x.Permission!.Name)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(x => new ComponentPermissionDto(x.ComponentPermissionId, x.ComponentId,
                x.Component!.Name, x.Component.Code, x.PermissionId, x.Permission!.Name, x.Permission.Code, x.IsActive))
            .ToListAsync(ct);
        return new PagedResult<ComponentPermissionDto> { Items = items, TotalCount = total, PageNumber = pageNumber, PageSize = pageSize };
    }

    public async Task<IEnumerable<ComponentPermissionDto>> GetPermissionsForComponentAsync(int componentId, CancellationToken ct = default) =>
        await _context.ComponentPermissions.Include(x => x.Component).Include(x => x.Permission)
            .Where(x => x.ComponentId == componentId && x.IsActive)
            .Select(x => new ComponentPermissionDto(x.ComponentPermissionId, x.ComponentId,
                x.Component!.Name, x.Component.Code, x.PermissionId, x.Permission!.Name, x.Permission.Code, x.IsActive))
            .ToListAsync(ct);

    public async Task<ComponentPermissionDto> AssignPermissionToComponentAsync(AssignPermissionToComponentRequest request, CancellationToken ct = default)
    {
        var existing = await _context.ComponentPermissions.IgnoreQueryFilters()
            .AnyAsync(x => x.ComponentId == request.ComponentId && x.PermissionId == request.PermissionId, ct);
        if (existing) throw new InvalidOperationException("This permission is already assigned to the component.");
        var cp = new ComponentPermission { ComponentId = request.ComponentId, PermissionId = request.PermissionId };
        _context.ComponentPermissions.Add(cp);
        await _context.SaveChangesAsync(ct);
        return (await _context.ComponentPermissions.Include(x => x.Component).Include(x => x.Permission)
            .Where(x => x.ComponentPermissionId == cp.ComponentPermissionId)
            .Select(x => new ComponentPermissionDto(x.ComponentPermissionId, x.ComponentId,
                x.Component!.Name, x.Component.Code, x.PermissionId, x.Permission!.Name, x.Permission.Code, x.IsActive))
            .FirstAsync(ct));
    }

    public async Task BulkAssignPermissionsAsync(BulkAssignPermissionsRequest request, CancellationToken ct = default)
    {
        var existingPermissionIds = await _context.ComponentPermissions.IgnoreQueryFilters()
            .Where(x => x.ComponentId == request.ComponentId)
            .Select(x => x.PermissionId).ToListAsync(ct);
        var newPermissions = request.PermissionIds
            .Where(pid => !existingPermissionIds.Contains(pid))
            .Select(pid => new ComponentPermission { ComponentId = request.ComponentId, PermissionId = pid });
        _context.ComponentPermissions.AddRange(newPermissions);
        await _context.SaveChangesAsync(ct);
    }

    public async Task RemovePermissionFromComponentAsync(int componentPermissionId, CancellationToken ct = default)
    {
        var cp = await _context.ComponentPermissions.FindAsync(new object[] { componentPermissionId }, ct)
            ?? throw new KeyNotFoundException($"ComponentPermission {componentPermissionId} not found.");
        cp.IsDeleted = true; cp.DateDeleted = DateTime.UtcNow; cp.DeletedBy = _currentUser.UserName;
        await _context.SaveChangesAsync(ct);
    }
}

// ============================================================
// ModuleComponent Service
// ============================================================
public class ModuleComponentService : IModuleComponentService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ModuleComponentService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context; _currentUser = currentUser;
    }

    public async Task<PagedResult<ModuleComponentDto>> GetModuleComponentsAsync(int pageNumber, int pageSize, int? moduleId, CancellationToken ct = default)
    {
        var query = _context.ModuleComponents.Include(x => x.Module).Include(x => x.Component).AsNoTracking();
        if (moduleId.HasValue) query = query.Where(x => x.ModuleId == moduleId.Value);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.SortOrder).ThenBy(x => x.Component!.Name)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(x => new ModuleComponentDto(x.ModuleComponentId, x.ModuleId, x.Module!.Name, x.Module.Code,
                x.ComponentId, x.Component!.Name, x.Component.Code, x.Component.Route, x.IsActive, x.SortOrder))
            .ToListAsync(ct);
        return new PagedResult<ModuleComponentDto> { Items = items, TotalCount = total, PageNumber = pageNumber, PageSize = pageSize };
    }

    public async Task<IEnumerable<ModuleComponentDto>> GetComponentsForModuleAsync(int moduleId, CancellationToken ct = default) =>
        await _context.ModuleComponents.Include(x => x.Module).Include(x => x.Component)
            .Where(x => x.ModuleId == moduleId && x.IsActive)
            .OrderBy(x => x.SortOrder)
            .Select(x => new ModuleComponentDto(x.ModuleComponentId, x.ModuleId, x.Module!.Name, x.Module.Code,
                x.ComponentId, x.Component!.Name, x.Component.Code, x.Component.Route, x.IsActive, x.SortOrder))
            .ToListAsync(ct);

    public async Task<ModuleComponentDto> AssignComponentToModuleAsync(AssignComponentToModuleRequest request, CancellationToken ct = default)
    {
        var existing = await _context.ModuleComponents.IgnoreQueryFilters()
            .AnyAsync(x => x.ModuleId == request.ModuleId && x.ComponentId == request.ComponentId, ct);
        if (existing) throw new InvalidOperationException("This component is already assigned to the module.");
        var mc = new ModuleComponent { ModuleId = request.ModuleId, ComponentId = request.ComponentId, SortOrder = request.SortOrder };
        _context.ModuleComponents.Add(mc);
        await _context.SaveChangesAsync(ct);
        return (await GetModuleComponentsAsync(1, 1, request.ModuleId, ct)).Items.Last();
    }

    public async Task BulkAssignComponentsAsync(BulkAssignComponentsRequest request, CancellationToken ct = default)
    {
        var existingComponentIds = await _context.ModuleComponents.IgnoreQueryFilters()
            .Where(x => x.ModuleId == request.ModuleId).Select(x => x.ComponentId).ToListAsync(ct);
        var newComponents = request.ComponentIds.Where(cid => !existingComponentIds.Contains(cid))
            .Select(cid => new ModuleComponent { ModuleId = request.ModuleId, ComponentId = cid });
        _context.ModuleComponents.AddRange(newComponents);
        await _context.SaveChangesAsync(ct);
    }

    public async Task RemoveComponentFromModuleAsync(int moduleComponentId, CancellationToken ct = default)
    {
        var mc = await _context.ModuleComponents.FindAsync(new object[] { moduleComponentId }, ct)
            ?? throw new KeyNotFoundException($"ModuleComponent {moduleComponentId} not found.");
        mc.IsDeleted = true; mc.DateDeleted = DateTime.UtcNow; mc.DeletedBy = _currentUser.UserName;
        await _context.SaveChangesAsync(ct);
    }
}

// ============================================================
// ModuleComponentPermission Service
// ============================================================
public class ModuleComponentPermissionService : IModuleComponentPermissionService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ModuleComponentPermissionService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context; _currentUser = currentUser;
    }

    public async Task<PagedResult<ModuleComponentPermissionDto>> GetModuleComponentPermissionsAsync(int pageNumber, int pageSize, int? moduleId, int? componentId, CancellationToken ct = default)
    {
        var query = _context.ModuleComponentPermissions
            .Include(x => x.Module).Include(x => x.Component).Include(x => x.Permission).AsNoTracking();
        if (moduleId.HasValue) query = query.Where(x => x.ModuleId == moduleId.Value);
        if (componentId.HasValue) query = query.Where(x => x.ComponentId == componentId.Value);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Module!.Name).ThenBy(x => x.Component!.Name).ThenBy(x => x.Permission!.Name)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(x => new ModuleComponentPermissionDto(x.ModuleComponentPermissionId, x.ModuleId,
                x.Module!.Name, x.Module.Code, x.ComponentId, x.Component!.Name, x.Component.Code,
                x.PermissionId, x.Permission!.Name, x.Permission.Code, x.IsActive))
            .ToListAsync(ct);
        return new PagedResult<ModuleComponentPermissionDto> { Items = items, TotalCount = total, PageNumber = pageNumber, PageSize = pageSize };
    }

    public async Task<IEnumerable<ModuleComponentPermissionDto>> GetEffectivePermissionsForModuleAsync(int moduleId, CancellationToken ct = default) =>
        await _context.ModuleComponentPermissions.Include(x => x.Module).Include(x => x.Component).Include(x => x.Permission)
            .Where(x => x.ModuleId == moduleId && x.IsActive)
            .Select(x => new ModuleComponentPermissionDto(x.ModuleComponentPermissionId, x.ModuleId,
                x.Module!.Name, x.Module.Code, x.ComponentId, x.Component!.Name, x.Component.Code,
                x.PermissionId, x.Permission!.Name, x.Permission.Code, x.IsActive))
            .ToListAsync(ct);

    public async Task<ModuleComponentPermissionDto> CreateAsync(CreateModuleComponentPermissionRequest request, CancellationToken ct = default)
    {
        var existing = await _context.ModuleComponentPermissions.IgnoreQueryFilters()
            .AnyAsync(x => x.ModuleId == request.ModuleId && x.ComponentId == request.ComponentId && x.PermissionId == request.PermissionId, ct);
        if (existing) throw new InvalidOperationException("This Module+Component+Permission mapping already exists.");
        var mcp = new ModuleComponentPermission { ModuleId = request.ModuleId, ComponentId = request.ComponentId, PermissionId = request.PermissionId };
        _context.ModuleComponentPermissions.Add(mcp);
        await _context.SaveChangesAsync(ct);
        return (await _context.ModuleComponentPermissions.Include(x => x.Module).Include(x => x.Component).Include(x => x.Permission)
            .Where(x => x.ModuleComponentPermissionId == mcp.ModuleComponentPermissionId)
            .Select(x => new ModuleComponentPermissionDto(x.ModuleComponentPermissionId, x.ModuleId,
                x.Module!.Name, x.Module.Code, x.ComponentId, x.Component!.Name, x.Component.Code,
                x.PermissionId, x.Permission!.Name, x.Permission.Code, x.IsActive))
            .FirstAsync(ct));
    }

    public async Task BulkCreateAsync(BulkCreateModuleComponentPermissionsRequest request, CancellationToken ct = default)
    {
        var existingPermIds = await _context.ModuleComponentPermissions.IgnoreQueryFilters()
            .Where(x => x.ModuleId == request.ModuleId && x.ComponentId == request.ComponentId)
            .Select(x => x.PermissionId).ToListAsync(ct);
        var newMcps = request.PermissionIds.Where(pid => !existingPermIds.Contains(pid))
            .Select(pid => new ModuleComponentPermission { ModuleId = request.ModuleId, ComponentId = request.ComponentId, PermissionId = pid });
        _context.ModuleComponentPermissions.AddRange(newMcps);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var mcp = await _context.ModuleComponentPermissions.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"ModuleComponentPermission {id} not found.");
        mcp.IsDeleted = true; mcp.DateDeleted = DateTime.UtcNow; mcp.DeletedBy = _currentUser.UserName;
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<EffectiveAccessDto>> GetAllEffectiveAccessAsync(CancellationToken ct = default) =>
        await _context.ModuleComponentPermissions.Include(x => x.Module).Include(x => x.Component).Include(x => x.Permission)
            .Where(x => x.IsActive)
            .OrderBy(x => x.Module!.Code).ThenBy(x => x.Component!.Code).ThenBy(x => x.Permission!.Code)
            .Select(x => new EffectiveAccessDto(
                x.Module!.Code, x.Component!.Code, x.Permission!.Code,
                x.Module.Name, x.Component.Name, x.Permission.Name))
            .ToListAsync(ct);
}
