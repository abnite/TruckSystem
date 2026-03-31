using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TruckSystem.Application.Context;
using TruckSystem.Application.Identity;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly ICurrentUserService _currentUser;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUserService currentUser)
        : base(options)
    {
        _currentUser = currentUser;
    }

    // Reference / Lookup
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<PublicHoliday> PublicHolidays => Set<PublicHoliday>();
    public DbSet<ExtraDaysCharge> ExtraDaysCharges => Set<ExtraDaysCharge>();
    public DbSet<WaiveDaysSetting> WaiveDaysSettings => Set<WaiveDaysSetting>();
    public DbSet<ByPassDays> ByPassDays => Set<ByPassDays>();
    public DbSet<OutstandingDays> OutstandingDays => Set<OutstandingDays>();
    public DbSet<ConditionType> ConditionTypes => Set<ConditionType>();
    public DbSet<WayBillMailRecipient> WayBillMailRecipients => Set<WayBillMailRecipient>();
    public DbSet<TerminalTransitConfig> TerminalTransitConfigs => Set<TerminalTransitConfig>();

    // Classic Truck System
    public DbSet<TruckRegister> TruckRegisters => Set<TruckRegister>();
    public DbSet<TruckEntry> TruckEntries => Set<TruckEntry>();
    public DbSet<ContainerDetail> ContainerDetails => Set<ContainerDetail>();
    public DbSet<ContainerAssignment> ContainerAssignments => Set<ContainerAssignment>();
    public DbSet<WaitingArea> WaitingAreas => Set<WaitingArea>();
    public DbSet<Waiver> Waivers => Set<Waiver>();
    public DbSet<PaymentDetail> PaymentDetails => Set<PaymentDetail>();
    public DbSet<ExtraDay> ExtraDays => Set<ExtraDay>();
    public DbSet<ExitTruck> ExitTrucks => Set<ExitTruck>();
    public DbSet<ContainerCondition> ContainerConditions => Set<ContainerCondition>();
    public DbSet<Interchange> Interchanges => Set<Interchange>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<TransferContainer> TransferContainers => Set<TransferContainer>();
    public DbSet<TransferNote> TransferNotes => Set<TransferNote>();
    public DbSet<AuditTrail> AuditTrails => Set<AuditTrail>();

    // TMS
    public DbSet<TmsTruckRegister> TmsTruckRegisters => Set<TmsTruckRegister>();
    public DbSet<TmsDriverRegistration> TmsDriverRegistrations => Set<TmsDriverRegistration>();
    public DbSet<TmsTruckEntry> TmsTruckEntries => Set<TmsTruckEntry>();
    public DbSet<TmsActivity> TmsActivities => Set<TmsActivity>();
    public DbSet<TmsContainerAssignment> TmsContainerAssignments => Set<TmsContainerAssignment>();
    public DbSet<TmsExitTruck> TmsExitTrucks => Set<TmsExitTruck>();
    public DbSet<TmsInterchange> TmsInterchanges => Set<TmsInterchange>();
    public DbSet<TmsContainerCondition> TmsContainerConditions => Set<TmsContainerCondition>();
    public DbSet<TmsContainerUpload> TmsContainerUploads => Set<TmsContainerUpload>();

    // Appointments
    public DbSet<SlotConfiguration> SlotConfigurations => Set<SlotConfiguration>();
    public DbSet<AppointmentSlot> AppointmentSlots => Set<AppointmentSlot>();
    public DbSet<TruckAppointment> TruckAppointments => Set<TruckAppointment>();
    public DbSet<AppointmentContainer> AppointmentContainers => Set<AppointmentContainer>();
    public DbSet<VesselActivityReport> VesselActivityReports => Set<VesselActivityReport>();

    // CentralLogin Access Control
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<Component> Components => Set<Component>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<ComponentPermission> ComponentPermissions => Set<ComponentPermission>();
    public DbSet<ModuleComponent> ModuleComponents => Set<ModuleComponent>();
    public DbSet<ModuleComponentPermission> ModuleComponentPermissions => Set<ModuleComponentPermission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditFields();
        var auditEntries = CreateAuditEntries();

        var result = await base.SaveChangesAsync(cancellationToken);

        if (auditEntries.Any())
        {
            AuditTrails.AddRange(auditEntries);
            await base.SaveChangesAsync(cancellationToken);
        }

        return result;
    }

    private void ApplyAuditFields()
    {
        var now = DateTime.UtcNow;
        var user = _currentUser.UserName ?? "system";

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is Domain.CommonEntity.BaseEntity baseEntity)
            {
                if (entry.State == EntityState.Added)
                {
                    baseEntity.DateCreated = now;
                    baseEntity.CreatedBy = user;
                }
            }
        }
    }

    private List<AuditTrail> CreateAuditEntries()
    {
        var auditEntries = new List<AuditTrail>();
        var now = DateTime.UtcNow;
        var user = _currentUser.UserName ?? "system";

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is AuditTrail) continue;
            if (entry.State == EntityState.Detached || entry.State == EntityState.Unchanged) continue;

            var audit = new AuditTrail
            {
                ChangedBy = user,
                ChangedDate = now,
                TableName = entry.Metadata.GetTableName(),
                TrailActivity = entry.State.ToString()
            };

            var keyValues = new Dictionary<string, object?>();
            var oldValues = new Dictionary<string, object?>();
            var newValues = new Dictionary<string, object?>();

            foreach (var prop in entry.Properties)
            {
                if (prop.Metadata.IsPrimaryKey())
                    keyValues[prop.Metadata.Name] = prop.CurrentValue;

                if (entry.State == EntityState.Modified)
                {
                    if (prop.IsModified)
                    {
                        oldValues[prop.Metadata.Name] = prop.OriginalValue;
                        newValues[prop.Metadata.Name] = prop.CurrentValue;
                    }
                }
                else if (entry.State == EntityState.Added)
                {
                    newValues[prop.Metadata.Name] = prop.CurrentValue;
                }
                else if (entry.State == EntityState.Deleted)
                {
                    oldValues[prop.Metadata.Name] = prop.OriginalValue;
                }
            }

            audit.KeyValues = JsonSerializer.Serialize(keyValues);
            audit.OldValues = oldValues.Any() ? JsonSerializer.Serialize(oldValues) : null;
            audit.NewValues = newValues.Any() ? JsonSerializer.Serialize(newValues) : null;

            auditEntries.Add(audit);
        }

        return auditEntries;
    }
}
