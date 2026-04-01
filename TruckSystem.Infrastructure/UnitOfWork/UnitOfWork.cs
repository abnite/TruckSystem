using TruckSystem.Application.Context;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly IApplicationDbContext _context;
    private bool _disposed;

    public UnitOfWork(
        IApplicationDbContext context,
        ITruckService trucks,
        IContainerService containers,
        IWaitingAreaService waitingAreas,
        IWaiverService waivers,
        IPaymentService payments,
        IExitTruckService exitTrucks,
        IInterchangeService interchanges,
        ITmsService tms,
        IAppointmentService appointments,
        ISettingsService settings,
        IDriverService drivers,
        IReportService reports,
        IConbisService conbis,
        IModuleService modules,
        IComponentService components,
        IPermissionService permissions,
        IComponentPermissionService componentPermissions,
        IModuleComponentService moduleComponents,
        IModuleComponentPermissionService moduleComponentPermissions)
    {
        _context = context;
        Trucks = trucks;
        Containers = containers;
        WaitingAreas = waitingAreas;
        Waivers = waivers;
        Payments = payments;
        ExitTrucks = exitTrucks;
        Interchanges = interchanges;
        Tms = tms;
        Appointments = appointments;
        Settings = settings;
        Drivers = drivers;
        Reports = reports;
        Conbis = conbis;
        Modules = modules;
        Components = components;
        Permissions = permissions;
        ComponentPermissions = componentPermissions;
        ModuleComponents = moduleComponents;
        ModuleComponentPermissions = moduleComponentPermissions;
    }

    public ITruckService Trucks { get; }
    public IContainerService Containers { get; }
    public IWaitingAreaService WaitingAreas { get; }
    public IWaiverService Waivers { get; }
    public IPaymentService Payments { get; }
    public IExitTruckService ExitTrucks { get; }
    public IInterchangeService Interchanges { get; }
    public ITmsService Tms { get; }
    public IAppointmentService Appointments { get; }
    public ISettingsService Settings { get; }
    public IDriverService Drivers { get; }
    public IReportService Reports { get; }
    public IConbisService Conbis { get; }
    public IModuleService Modules { get; }
    public IComponentService Components { get; }
    public IPermissionService Permissions { get; }
    public IComponentPermissionService ComponentPermissions { get; }
    public IModuleComponentService ModuleComponents { get; }
    public IModuleComponentPermissionService ModuleComponentPermissions { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        if (!_disposed) _disposed = true;
    }
}
