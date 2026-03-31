using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Infrastructure.Persistence.Configurations;

public class ModuleConfiguration : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> builder)
    {
        builder.HasKey(x => x.ModuleId);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class ComponentConfiguration : IEntityTypeConfiguration<Component>
{
    public void Configure(EntityTypeBuilder<Component> builder)
    {
        builder.HasKey(x => x.ComponentId);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.Route).HasMaxLength(500);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.HasKey(x => x.PermissionId);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class ComponentPermissionConfiguration : IEntityTypeConfiguration<ComponentPermission>
{
    public void Configure(EntityTypeBuilder<ComponentPermission> builder)
    {
        builder.HasKey(x => x.ComponentPermissionId);
        builder.HasIndex(x => new { x.ComponentId, x.PermissionId }).IsUnique();
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasOne(x => x.Component).WithMany(x => x.ComponentPermissions).HasForeignKey(x => x.ComponentId);
        builder.HasOne(x => x.Permission).WithMany(x => x.ComponentPermissions).HasForeignKey(x => x.PermissionId);
    }
}

public class ModuleComponentConfiguration : IEntityTypeConfiguration<ModuleComponent>
{
    public void Configure(EntityTypeBuilder<ModuleComponent> builder)
    {
        builder.HasKey(x => x.ModuleComponentId);
        builder.HasIndex(x => new { x.ModuleId, x.ComponentId }).IsUnique();
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasOne(x => x.Module).WithMany(x => x.ModuleComponents).HasForeignKey(x => x.ModuleId);
        builder.HasOne(x => x.Component).WithMany(x => x.ModuleComponents).HasForeignKey(x => x.ComponentId);
    }
}

public class ModuleComponentPermissionConfiguration : IEntityTypeConfiguration<ModuleComponentPermission>
{
    public void Configure(EntityTypeBuilder<ModuleComponentPermission> builder)
    {
        builder.HasKey(x => x.ModuleComponentPermissionId);
        builder.HasIndex(x => new { x.ModuleId, x.ComponentId, x.PermissionId }).IsUnique();
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasOne(x => x.Module).WithMany(x => x.ModuleComponentPermissions).HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Component).WithMany(x => x.ModuleComponentPermissions).HasForeignKey(x => x.ComponentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Permission).WithMany(x => x.ModuleComponentPermissions).HasForeignKey(x => x.PermissionId).OnDelete(DeleteBehavior.Restrict);
    }
}
