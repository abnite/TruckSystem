using Microsoft.EntityFrameworkCore;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Application.Context;

public interface IApplicationDbContext
{
    // Reference / Lookup
    DbSet<Unit> Units { get; }
    DbSet<Country> Countries { get; }
    DbSet<Driver> Drivers { get; }
    DbSet<PublicHoliday> PublicHolidays { get; }
    DbSet<ExtraDaysCharge> ExtraDaysCharges { get; }
    DbSet<WaiveDaysSetting> WaiveDaysSettings { get; }
    DbSet<ByPassDays> ByPassDays { get; }
    DbSet<OutstandingDays> OutstandingDays { get; }
    DbSet<ConditionType> ConditionTypes { get; }
    DbSet<WayBillMailRecipient> WayBillMailRecipients { get; }
    DbSet<TerminalTransitConfig> TerminalTransitConfigs { get; }

    // Classic Truck System
    DbSet<TruckRegister> TruckRegisters { get; }
    DbSet<TruckEntry> TruckEntries { get; }
    DbSet<ContainerDetail> ContainerDetails { get; }
    DbSet<ContainerAssignment> ContainerAssignments { get; }
    DbSet<WaitingArea> WaitingAreas { get; }
    DbSet<Waiver> Waivers { get; }
    DbSet<PaymentDetail> PaymentDetails { get; }
    DbSet<ExtraDay> ExtraDays { get; }
    DbSet<ExitTruck> ExitTrucks { get; }
    DbSet<ContainerCondition> ContainerConditions { get; }
    DbSet<Interchange> Interchanges { get; }
    DbSet<Transfer> Transfers { get; }
    DbSet<TransferContainer> TransferContainers { get; }
    DbSet<TransferNote> TransferNotes { get; }
    DbSet<AuditTrail> AuditTrails { get; }

    // TMS
    DbSet<TmsTruckRegister> TmsTruckRegisters { get; }
    DbSet<TmsDriverRegistration> TmsDriverRegistrations { get; }
    DbSet<TmsTruckEntry> TmsTruckEntries { get; }
    DbSet<TmsActivity> TmsActivities { get; }
    DbSet<TmsContainerAssignment> TmsContainerAssignments { get; }
    DbSet<TmsExitTruck> TmsExitTrucks { get; }
    DbSet<TmsInterchange> TmsInterchanges { get; }
    DbSet<TmsContainerCondition> TmsContainerConditions { get; }
    DbSet<TmsContainerUpload> TmsContainerUploads { get; }

    // Appointments
    DbSet<SlotConfiguration> SlotConfigurations { get; }
    DbSet<AppointmentSlot> AppointmentSlots { get; }
    DbSet<TruckAppointment> TruckAppointments { get; }
    DbSet<AppointmentContainer> AppointmentContainers { get; }
    DbSet<VesselActivityReport> VesselActivityReports { get; }

    // CentralLogin Access Control
    DbSet<Module> Modules { get; }
    DbSet<Component> Components { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<ComponentPermission> ComponentPermissions { get; }
    DbSet<ModuleComponent> ModuleComponents { get; }
    DbSet<ModuleComponentPermission> ModuleComponentPermissions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
