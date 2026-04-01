using TruckSystem.Application.Interfaces;

namespace TruckSystem.Application.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    // Business Services
    ITruckService Trucks { get; }
    IContainerService Containers { get; }
    IWaitingAreaService WaitingAreas { get; }
    IWaiverService Waivers { get; }
    IPaymentService Payments { get; }
    IExitTruckService ExitTrucks { get; }
    IInterchangeService Interchanges { get; }
    ITmsService Tms { get; }
    IAppointmentService Appointments { get; }
    ISettingsService Settings { get; }
    IDriverService Drivers { get; }
    IReportService Reports { get; }

    // Conbis External MySQL Read-Only Service
    IConbisService Conbis { get; }

    // CentralLogin Access Control Services
    IModuleService Modules { get; }
    IComponentService Components { get; }
    IPermissionService Permissions { get; }
    IComponentPermissionService ComponentPermissions { get; }
    IModuleComponentService ModuleComponents { get; }
    IModuleComponentPermissionService ModuleComponentPermissions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
