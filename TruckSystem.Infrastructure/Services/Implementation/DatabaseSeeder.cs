using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TruckSystem.Domain.Entities;
using TruckSystem.Infrastructure.Persistence;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class DatabaseSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(ApplicationDbContext context, ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        await _context.Database.MigrateAsync();

        await SeedCountriesAsync();
        await SeedUnitsAsync();
        await SeedDriversAsync();
        await SeedExtraDaysChargeAsync();
        await SeedByPassDaysAsync();
        await SeedAccessControlAsync();
        await _context.SaveChangesAsync();

        _logger.LogInformation("Database seeding completed.");
    }

    private async Task SeedCountriesAsync()
    {
        if (!await _context.Countries.AnyAsync())
        {
            _context.Countries.AddRange(
                new Country { CountryName = "Ghana" },
                new Country { CountryName = "Nigeria" },
                new Country { CountryName = "Togo" },
                new Country { CountryName = "Benin" },
                new Country { CountryName = "Ivory Coast" },
                new Country { CountryName = "Burkina Faso" }
            );
            _logger.LogInformation("Countries seeded.");
        }
    }

    private async Task SeedUnitsAsync()
    {
        if (!await _context.Units.AnyAsync())
        {
            _context.Units.AddRange(
                new Unit { UnitName = "Main Port Terminal", UnitFreeDays = 3, EntryType = "Standard" },
                new Unit { UnitName = "Terminal 1", UnitFreeDays = 3, EntryType = "Standard" },
                new Unit { UnitName = "Terminal 2", UnitFreeDays = 3, EntryType = "Standard" }
            );
            _logger.LogInformation("Units seeded.");
        }
    }

    private async Task SeedDriversAsync()
    {
        if (!await _context.Drivers.AnyAsync())
        {
            var ghana = await _context.Countries.FirstOrDefaultAsync(c => c.CountryName == "Ghana");
            if (ghana != null)
            {
                _context.Drivers.Add(new Driver
                {
                    FirstName = "N/A", LastName = "N/A",
                    LicenseNo = "N/A", LicenseExpireDate = DateTime.UtcNow.AddYears(10),
                    CountryId = ghana.CountryId
                });
            }
            _logger.LogInformation("Default driver seeded.");
        }
    }

    private async Task SeedExtraDaysChargeAsync()
    {
        if (!await _context.ExtraDaysCharges.AnyAsync())
        {
            _context.ExtraDaysCharges.Add(new ExtraDaysCharge { ChargeAmount = 50.00m, Status = true });
            _logger.LogInformation("Default extra days charge seeded.");
        }
    }

    private async Task SeedByPassDaysAsync()
    {
        if (!await _context.ByPassDays.AnyAsync())
        {
            _context.ByPassDays.Add(new ByPassDays { NumberOfDays = 3, IsActive = true });
            _logger.LogInformation("ByPassDays seeded.");
        }
    }

    private async Task SeedAccessControlAsync()
    {
        if (await _context.Modules.IgnoreQueryFilters().AnyAsync()) return;

        // Permissions
        var permissions = new[]
        {
            new Permission { Code = "VIEW", Name = "View", Description = "Can view / read data" },
            new Permission { Code = "CREATE", Name = "Create", Description = "Can create new records" },
            new Permission { Code = "EDIT", Name = "Edit", Description = "Can edit existing records" },
            new Permission { Code = "DELETE", Name = "Delete", Description = "Can delete records" },
            new Permission { Code = "APPROVE", Name = "Approve", Description = "Can approve requests" },
            new Permission { Code = "ASSIGN", Name = "Assign", Description = "Can perform assignments" },
            new Permission { Code = "EXPORT", Name = "Export", Description = "Can export data" },
            new Permission { Code = "PRINT", Name = "Print", Description = "Can print documents" },
        };
        _context.Permissions.AddRange(permissions);
        await _context.SaveChangesAsync();

        // Components
        var components = new[]
        {
            new Component { Code = "DASHBOARD", Name = "Dashboard", Route = "/dashboard", SortOrder = 1 },
            new Component { Code = "TRUCK_REGISTER", Name = "Truck Register", Route = "/trucks/register", SortOrder = 2 },
            new Component { Code = "TRUCK_ENTRY", Name = "Truck Entry", Route = "/trucks/entry", SortOrder = 3 },
            new Component { Code = "TRUCK_EXIT", Name = "Truck Exit", Route = "/trucks/exit", SortOrder = 4 },
            new Component { Code = "CONTAINERS", Name = "Containers", Route = "/containers", SortOrder = 5 },
            new Component { Code = "WAIVERS", Name = "Waivers", Route = "/waivers", SortOrder = 6 },
            new Component { Code = "PAYMENTS", Name = "Payments", Route = "/payments", SortOrder = 7 },
            new Component { Code = "INTERCHANGES", Name = "Interchanges", Route = "/interchanges", SortOrder = 8 },
            new Component { Code = "TMS_TRUCKS", Name = "TMS Trucks", Route = "/tms/trucks", SortOrder = 9 },
            new Component { Code = "TMS_ENTRIES", Name = "TMS Truck Entries", Route = "/tms/entries", SortOrder = 10 },
            new Component { Code = "APPOINTMENTS", Name = "Appointments", Route = "/appointments", SortOrder = 11 },
            new Component { Code = "REPORTS", Name = "Reports", Route = "/reports", SortOrder = 12 },
            new Component { Code = "SETTINGS", Name = "Settings", Route = "/settings", SortOrder = 13 },
            new Component { Code = "ACCESS_MODULES", Name = "Modules", Route = "/access/modules", SortOrder = 14 },
            new Component { Code = "ACCESS_COMPONENTS", Name = "Components", Route = "/access/components", SortOrder = 15 },
            new Component { Code = "ACCESS_PERMISSIONS", Name = "Permissions", Route = "/access/permissions", SortOrder = 16 },
        };
        _context.Components.AddRange(components);

        // Module
        var module = new Module { Code = "TRUCKSYSTEM", Name = "Truck System", Description = "Port Truck Management System", SortOrder = 1 };
        _context.Modules.Add(module);
        await _context.SaveChangesAsync();

        // ModuleComponents
        foreach (var component in components)
        {
            _context.ModuleComponents.Add(new ModuleComponent
            {
                ModuleId = module.ModuleId,
                ComponentId = component.ComponentId,
                SortOrder = component.SortOrder
            });
        }

        // ComponentPermissions for all components
        var allPerms = await _context.Permissions.ToListAsync();
        foreach (var component in components)
        {
            foreach (var perm in allPerms)
            {
                _context.ComponentPermissions.Add(new ComponentPermission
                {
                    ComponentId = component.ComponentId,
                    PermissionId = perm.PermissionId
                });
            }
        }

        // ModuleComponentPermissions
        foreach (var component in components)
        {
            foreach (var perm in allPerms)
            {
                _context.ModuleComponentPermissions.Add(new ModuleComponentPermission
                {
                    ModuleId = module.ModuleId,
                    ComponentId = component.ComponentId,
                    PermissionId = perm.PermissionId
                });
            }
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("CentralLogin access-control entities seeded.");
    }
}
