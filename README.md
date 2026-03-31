# TruckSystem — Clean Architecture Web API

Rebuilt from legacy ASP.NET Core 2.1 MVC into a production-ready **ASP.NET Core 8 Web API** using Clean Architecture.

---

## Solution Structure

```
TruckSystem.sln
├── TruckSystem.Domain          — Entities, Enums, Base classes (no EF, no infra)
├── TruckSystem.Application     — Interfaces, DTOs, IUnitOfWork, IAppDbContext, Options
├── TruckSystem.Infrastructure  — DbContext, EF configs, Services, Mappings, DI
└── TruckSystem.WebApi          — Controllers, Program.cs, Middleware, Swagger
```

**Dependency direction:**
`WebApi → Infrastructure → Application → Domain`
`WebApi → Application`
`Application → Domain`
`Domain → (none)`

---

## Quick Start

### 1. Prerequisites
- .NET 8 SDK
- SQL Server (2019+)
- Git

### 2. Clone & Configure

```bash
git clone <repo>
cd TruckSystem
```

Edit `TruckSystem.WebApi/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "TruckDefault": "Server=.;Database=TruckDB;User ID=sa;Password=...;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Issuer": "CentralLogin",
    "Audience": "TruckSystem",
    "SecretKey": "your-centrallogin-secret-key-minimum-32-chars"
  }
}
```

### 3. Apply Migrations

```bash
cd TruckSystem.WebApi
dotnet ef migrations add InitialCreate --project ../TruckSystem.Infrastructure --startup-project .
dotnet ef database update --project ../TruckSystem.Infrastructure --startup-project .
```

### 4. Seed the Database

The seeder runs automatically on startup in Development, or manually:
```bash
dotnet run --project TruckSystem.WebApi -- --seed
```

Seeds:
- Countries (Ghana, Nigeria, Togo, etc.)
- Units / Terminals
- Default N/A Driver
- Default ExtraDaysCharge (50.00)
- ByPassDays configuration
- **Full CentralLogin access-control structure** (Module, Components, Permissions, mappings)

### 5. Run

```bash
dotnet run --project TruckSystem.WebApi
```

Swagger UI opens at: `http://localhost:5050`

---

## CentralLogin Integration

This API is designed to be onboarded into CentralLogin from day one.

### Authentication
- Receives **JWT Bearer tokens** issued by CentralLogin
- Validates issuer, audience, lifetime, and signing key
- Extracts claims: `sub` (userId), `preferred_username`, `email`, `unit_id`, `role`, `permission`

### JWT Configuration (`appsettings.json → Jwt`)
```json
{
  "Jwt": {
    "Issuer":          "CentralLogin",
    "Audience":        "TruckSystem",
    "SecretKey":       "<shared-secret-from-centrallogin>",
    "ExpiryMinutes":   60,
    "ValidateIssuer":  true,
    "ValidateAudience": true,
    "ValidateLifetime": true
  }
}
```

### Access-Control Entities (pre-seeded)
| Entity | Purpose |
|---|---|
| `Module` | Application/functional area (e.g. TRUCKSYSTEM) |
| `Component` | Screen, feature, or menu item |
| `Permission` | Action (VIEW, CREATE, EDIT, DELETE, APPROVE, ASSIGN, EXPORT, PRINT) |
| `ComponentPermission` | Valid permissions for each component |
| `ModuleComponent` | Components belonging to a module |
| `ModuleComponentPermission` | **Final assignable rule**: Module + Component + Permission |

CentralLogin assigns users access by referencing `ModuleComponentPermission` records.

---

## API Endpoints

### Business Modules

| Controller | Base Route | Description |
|---|---|---|
| `TrucksController` | `/api/trucks` | Truck register + entry management |
| `ExitTrucksController` | `/api/exittrucks` | Truck exit processing |
| `ContainersController` | `/api/containers` | Container details + assignment |
| `WaiversController` | `/api/waivers` | Extra-day waivers + waiting area |
| `PaymentsController` | `/api/payments` | Payment recording |
| `InterchangesController` | `/api/interchanges` | Interchanges + transfer notes |
| `TmsController` | `/api/tms` | TMS trucks, drivers, entries |
| `AppointmentsController` | `/api/appointments` | Slot booking system |
| `SettingsController` | `/api/settings` | Units, countries, public holidays |
| `ReportsController` | `/api/reports` | Dashboard + operational reports |

### CentralLogin Access Control

| Controller | Base Route |
|---|---|
| `ModulesController` | `/api/modules` |
| `ComponentsController` | `/api/components` |
| `PermissionsController` | `/api/permissions` |
| `ComponentPermissionsController` | `/api/componentpermissions` |
| `ModuleComponentsController` | `/api/modulecomponents` |
| `ModuleComponentPermissionsController` | `/api/modulecomponentpermissions` |

All access-control endpoints require the `CanManageAccessControl` policy (Admin role).

---

## Authorization Policies

| Policy | Roles |
|---|---|
| `CanViewTrucks` | All authenticated users |
| `CanManageTrucks` | Admin, Operation |
| `CanDeleteTrucks` | Admin |
| `CanManageWaivers` | Admin, Operation, Audit |
| `CanManageContainers` | Admin, Operation |
| `CanExitTruck` | Admin, Operation, Security |
| `CanManageInterchanges` | Admin, Operation |
| `CanManageSettings` | Admin |
| `CanViewReports` | Admin, Operation, Audit |
| `CanManageAccessControl` | Admin |
| `CanManageTms` | Admin, Operation, OperationT1, OperationT2 |
| `CanManageAppointments` | Admin, Operation, Logistics |

Roles come from CentralLogin JWT claims (`role` claim).

---

## Business Rules Preserved

1. **Payable Nights Calculation** — Excludes Sundays and configured public holidays (`DateCalculationHelper`)
2. **Free Days** — Each terminal (`Unit`) has configurable free days before charges begin
3. **Waiver Limit** — `WaiveDaysSetting` caps total waivable days per terminal
4. **Interchange Number Format** — `{UnitCode}-{EntryId:D9}-{Month}-{Year}` (e.g. `MPS-000123456-3-2025`)
5. **Transfer Note Format** — `{UnitCode}-TN-{EntryId:D9}-{Month}{Year}`
6. **Soft Deletes** — All entities use `IsDeleted` flag; EF query filters applied globally
7. **Audit Trail** — Every Save automatically writes to `AuditTrails` with old/new JSON values
8. **Truck Availability** — `TruckRegister.IsAvailable` toggled on entry creation / exit processing
9. **Waiting Area** — Opened automatically on truck entry; closed on exit

---

## Migration Notes (MVC → Clean Architecture API)

| MVC Artefact | New Location |
|---|---|
| `Models/*.cs` | `TruckSystem.Domain/Entities/` |
| `Data/TruckDbContext.cs` | `TruckSystem.Infrastructure/Persistence/ApplicationDbContext.cs` |
| `ViewModels/*.cs` | `TruckSystem.Application/DTO/**/*.cs` |
| `Service/*.cs` | `TruckSystem.Infrastructure/Services/Implementation/` |
| `Interfaces/*.cs` | `TruckSystem.Application/Interfaces/` |
| `Mappings/*.cs` | `TruckSystem.Infrastructure/MappingProfiles/` |
| `ApplicationClass/DataHelper.cs` | `TruckSystem.Infrastructure/Helpers/DateCalculationHelper.cs` + `InterchangeNumberGenerator.cs` |
| `Controllers/*.cs` | `TruckSystem.WebApi/Controllers/` (thin, no business logic) |
| Cookie Auth / IdentityUser | Removed — JWT from CentralLogin |
| Razor Views | Removed — Angular frontend will consume the API |
| SignalR Hub | Not included in this phase — add as separate feature |
| Conbis MySQL integration | Architecture is ready; add `ConbisService` + separate DbContext when needed |
| Background Services | Not included in this phase — add as `IHostedService` in Infrastructure |

### Assumptions Made
1. The Conbis MySQL integration is read-only and can be added as a separate optional service
2. Background services (ContainerUpload, AssignmentExpiry, ExitEmpty) will be added as a follow-up
3. Barcode/QR code generation will be handled by the Angular frontend or a dedicated document service
4. Email (MailKit) notifications will be added as a separate notification service
5. SignalR real-time updates will be a separate enhancement phase
6. The legacy `ApplicationUser` identity is replaced entirely by CentralLogin JWT claims
7. User management is handled by CentralLogin — no user CRUD endpoints in this API
8. Charge amounts (`ExtraDaysCharge`) are managed via Settings; the API enforces whatever charge is active
