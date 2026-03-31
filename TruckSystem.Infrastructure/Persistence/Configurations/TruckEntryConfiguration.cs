using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Infrastructure.Persistence.Configurations;

public class TruckEntryConfiguration : IEntityTypeConfiguration<TruckEntry>
{
    public void Configure(EntityTypeBuilder<TruckEntry> builder)
    {
        builder.HasKey(x => x.TruckEntryId);
        builder.Property(x => x.InterchangeNo).HasMaxLength(100);
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasOne(x => x.TruckRegister).WithMany(x => x.TruckEntries).HasForeignKey(x => x.TruckRegisterId);
        builder.HasOne(x => x.Driver).WithMany(x => x.TruckEntries).HasForeignKey(x => x.DriverId);
        builder.HasOne(x => x.Unit).WithMany(x => x.TruckEntries).HasForeignKey(x => x.UnitId);
        builder.HasOne(x => x.ExitTruck).WithOne(x => x.TruckEntry).HasForeignKey<ExitTruck>(x => x.TruckEntryId);
        builder.HasOne(x => x.Interchange).WithOne(x => x.TruckEntry).HasForeignKey<Interchange>(x => x.TruckEntryId);
        builder.HasOne(x => x.TransferNote).WithOne(x => x.TruckEntry).HasForeignKey<TransferNote>(x => x.TruckEntryId);
    }
}
