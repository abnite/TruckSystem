using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Infrastructure.Persistence.Configurations;

public class TmsTruckRegisterConfiguration : IEntityTypeConfiguration<TmsTruckRegister>
{
    public void Configure(EntityTypeBuilder<TmsTruckRegister> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TruckNo).IsRequired().HasMaxLength(50);
        builder.HasIndex(x => x.TruckNo).IsUnique();
        builder.Property(x => x.CompanyName).HasMaxLength(200);
        builder.Property(x => x.TinNumber).HasMaxLength(50);
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasOne(x => x.Country).WithMany().HasForeignKey(x => x.CountryId);
    }
}

public class TmsTruckEntryConfiguration : IEntityTypeConfiguration<TmsTruckEntry>
{
    public void Configure(EntityTypeBuilder<TmsTruckEntry> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasOne(x => x.TmsTruckRegister).WithMany(x => x.TruckEntries).HasForeignKey(x => x.TmsTruckRegisterId);
        builder.HasOne(x => x.TmsDriverRegistration).WithMany(x => x.TruckEntries).HasForeignKey(x => x.TmsDriverRegistrationId);
        builder.HasOne(x => x.Unit).WithMany().HasForeignKey(x => x.UnitId);
        builder.HasOne(x => x.ExitTruck).WithOne(x => x.TmsTruckEntry).HasForeignKey<TmsExitTruck>(x => x.TmsTruckEntryId);
        builder.HasOne(x => x.Interchange).WithOne(x => x.TmsTruckEntry).HasForeignKey<TmsInterchange>(x => x.TmsTruckEntryId);
    }
}

public class AppointmentSlotConfiguration : IEntityTypeConfiguration<AppointmentSlot>
{
    public void Configure(EntityTypeBuilder<AppointmentSlot> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TerminalLocation).IsRequired().HasMaxLength(100);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class TruckAppointmentConfiguration : IEntityTypeConfiguration<TruckAppointment>
{
    public void Configure(EntityTypeBuilder<TruckAppointment> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TruckLicense).IsRequired().HasMaxLength(50);
        builder.Property(x => x.DriverName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.AgencyEmail).IsRequired().HasMaxLength(200);
        builder.Property(x => x.DriverContact).IsRequired().HasMaxLength(50);
        builder.Property(x => x.ReferenceNumber).HasMaxLength(100);
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasOne(x => x.Slot).WithMany(x => x.Appointments).HasForeignKey(x => x.AppointmentSlotId);
    }
}
