using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using System.Threading;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TruckSystem.Models;
using TruckSystem.ApplicationClass;
using TruckSystem.Models.Appointments;
using TruckSystem.Models.MPS;

namespace TruckSystem.Data
{
    public class TruckDbContext : IdentityDbContext<ApplicationUser, ApplicationRoles, string>
    {
        private readonly IHttpContextAccessor accessor;
        public UserManager<ApplicationUser> userManager;

        public TruckDbContext(DbContextOptions<TruckDbContext> o, IHttpContextAccessor accessor) : base(o)
        {
            this.accessor = accessor;
            Database.SetCommandTimeout(160);
        }

        public DbSet<Truck> Trucks { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<ContainerAssignment> ContainerAssignments { get; set; }
        public DbSet<PaymentDetail> PaymentDetails { get; set; }
        public DbSet<ContainerDetail> ContainerDetails { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Waiver> Waivers { get; set; }
        public DbSet<ExtraDay> ExtraDays { get; set; }
        public DbSet<AuditTrail> AuditTrails { get; set; }
        public DbSet<WaiveDaysSetting> waiveDays { get; set; }
        public DbSet<TruckRegister> TruckRegisters { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<ExitTruck> ExitTrucks { get; set; }
        public DbSet<TruckEntry> TruckEntries { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<ExtraDaysCharge> ExtraDaysCharges { get; set; }
        public DbSet<WaitingArea> WaitingAreas { get; set; }
        public DbSet<PublicHoliday> publicHolidays { get; set; }
        public DbSet<Transfer> Transfers { get; set; }
        public DbSet<TransferContainer> transferContainers { get; set; }
        public DbSet<WayBillMailRecipient> wayBillMailRecipients { get; set; }
        public DbSet<OutstandingDays> outstandingDays { get; set; }
        public DbSet<ByPassDays> ByPassDays { get; set; }
        public DbSet<Interchange> Interchanges { get; set; }

        public DbSet<ContainerCondition> ContainerConditions { get; set; }
        public DbSet<conditionTypes> conditionalTypes { get; set; }
        public DbSet<TmsDriverRegistration> TmsDriverRegistrations { get; set; }
        public DbSet<TmsTruckRegister> TmsTruckRegisters { get; set; }
        public DbSet<TmsActivity> TmsActivities { get; set; }
        public DbSet<TmsContainerDetails> TmsContainerDetails { get; set; }
        public DbSet<TmsContainerLoading> TmsContainerLoadings { get; set; }
        public DbSet<TmsExitTruck> TmsExitTrucks { get; set; }
        public DbSet<TmsTruckEntry> TmsTruckEntries { get; set; }
        public DbSet<TmsTruckDailyAssignment> TmsTruckDailyAssignments { get; set; }
        public DbSet<TmsContainerAssignment>TmsContainerAssignments { get; set; }
        public DbSet<TmsInterchange>TmsInterchanges { get; set; }
        public DbSet<TmsContainerCondition> TmsContainerConditions { get; set; }
        public DbSet<TmsContainerUpload> TmsContainerUploads { get; set; }
        public DbSet<TerminalTransitConfig>TerminalTransitConfigs { get; set; }
        
        public DbSet<TransferNote> TransferNotes { get; set; }
        public DbSet<AppointmentContainer> AppointmentContainers{ get; set; }
        public DbSet<AppointmentSlot> AppointmentSlots { get; set; }
        public DbSet<SlotConfiguration> SlotConfigurations { get; set; }
        public DbSet<TruckAppointment> TruckAppointments  { get; set; }
        public DbSet<TruckVisitDetail> TruckVisitDetails { get; set; }
        public DbSet<VesselActivityReport> VesselActivityReports { get; set; }
        public DbSet<TmsReceivedContainerCondition> TmsReceivedContainerConditions { get; set; }




       public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            var auditEntries = OnBeforeSaveChanges();
            var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
            await OnAfterSaveChanges(auditEntries);
            return result;
        }

        private List<AuditEntry> OnBeforeSaveChanges()
        {
            ChangeTracker.DetectChanges();
            var auditEntries = new List<AuditEntry>();
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is AuditTrail || entry.State == EntityState.Detached ||
                    entry.State == EntityState.Unchanged)
                    continue;

                var auditEntry = new AuditEntry(entry);
                auditEntry.TableName = entry.Metadata.Relational().TableName;
                auditEntries.Add(auditEntry);

                foreach (var property in entry.Properties)
                {
                    if (property.IsTemporary)
                    {
                        // value will be generated by the database, get the value after saving
                        auditEntry.TemporaryProperties.Add(property);
                        continue;
                    }

                    string propertyName = property.Metadata.Name;
                    if (property.Metadata.IsPrimaryKey())
                    {
                        auditEntry.KeyValues[propertyName] = property.CurrentValue;
                        auditEntry.ChangedBy = GetLoggedInuser();
                        auditEntry.Ipaddress = UserIP();
                        continue;
                    }

                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditEntry.NewValues[propertyName] = property.CurrentValue;
                            auditEntry.TrailActivity = "Add New";
                            auditEntry.ChangedBy = GetLoggedInuser();
                            auditEntry.Ipaddress = UserIP();
                            break;

                        case EntityState.Deleted:
                            auditEntry.OldValues[propertyName] = property.OriginalValue;
                            break;

                        case EntityState.Modified:
                            if (property.IsModified)
                            {
                                auditEntry.TrailActivity = "UPDATE";
                                auditEntry.ChangedBy = GetLoggedInuser();
                                auditEntry.Ipaddress = UserIP();

                                auditEntry.OldValues[propertyName] = property.OriginalValue;
                                auditEntry.NewValues[propertyName] = property.CurrentValue;
                            }

                            break;
                    }
                }
            }

            // Save audit entities that have all the modifications
            foreach (var auditEntry in auditEntries.Where(_ => !_.HasTemporaryProperties))
            {
                AuditTrails.Add(auditEntry.ToAudit());
            }

            // keep a list of entries where the value of some properties are unknown at this step
            return auditEntries.Where(_ => _.HasTemporaryProperties).ToList();
        }

        private Task OnAfterSaveChanges(List<AuditEntry> auditEntries)
        {
            if (auditEntries == null || auditEntries.Count == 0)
                return Task.CompletedTask;

            foreach (var auditEntry in auditEntries)
            {
                // Get the final value of the temporary properties
                foreach (var prop in auditEntry.TemporaryProperties)
                {
                    if (prop.Metadata.IsPrimaryKey())
                    {
                        auditEntry.KeyValues[prop.Metadata.Name] = prop.CurrentValue;
                    }
                    else
                    {
                        auditEntry.NewValues[prop.Metadata.Name] = prop.CurrentValue;
                    }
                }

                // Save the Audit entry
                AuditTrails.Add(auditEntry.ToAudit());
            }

            return SaveChangesAsync();

        }

        public string GetLoggedInuser()
        {
            if (accessor?.HttpContext?.User?.Identity?.IsAuthenticated == true)
            {
                var User = accessor.HttpContext.User.Identity.Name;
                return User;
            }
            return "services";
        }

        public string UserIP()
        {
            // Check if running in an HTTP context
            if (accessor?.HttpContext?.Connection?.RemoteIpAddress != null)
            {
                return accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            }

            // If not in an HTTP context (like background service), return "Service IP"
            return "Service IP";
        }
    }

}
