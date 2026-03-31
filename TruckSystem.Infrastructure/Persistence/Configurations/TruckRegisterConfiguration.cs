using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Infrastructure.Persistence.Configurations;

public class TruckRegisterConfiguration : IEntityTypeConfiguration<TruckRegister>
{
    public void Configure(EntityTypeBuilder<TruckRegister> builder)
    {
        builder.HasKey(x => x.TruckRegisterId);
        builder.Property(x => x.TruckNo).IsRequired().HasMaxLength(50);
        builder.HasIndex(x => x.TruckNo).IsUnique();
        builder.Property(x => x.AxleType).HasMaxLength(50);
        builder.Property(x => x.Colour).HasMaxLength(50);
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasOne(x => x.Country).WithMany(x => x.TruckRegisters).HasForeignKey(x => x.CountryId);
    }
}
