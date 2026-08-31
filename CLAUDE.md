# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build Commands

```bash
# Build the solution
dotnet build JoJosInventory.sln

# Build in Release mode
dotnet build JoJosInventory.sln -c Release

# Run the desktop application
dotnet run --project JoJosInventory/JoJosInventory.csproj
```

## Project Overview

JoJosInventory manages printed products, raw materials (base materials), customer orders and
manufacturing orders for a printing business with shops in several cities. The desktop app is
Windows Forms; a Blazor Server web app is being built alongside it, sharing the same data layer.

The database is small: the largest table is ~11k rows and there are 6 active users.

## Projects

| Project | TFM | What it is |
|---|---|---|
| `JoJosInventory.Core` | net8.0 | Data + business layer. **No UI dependencies** — keep it that way |
| `JoJosInventory` | net8.0-windows | The WinForms desktop app |
| `JoJosInventory.Web` | net8.0 | Blazor Server app (MudBlazor), all ten modules ported |
| `tools/VerifyInventory` | net8.0 | Test harness for the inventory arithmetic (see below) |

Anything that needs `System.Windows.Forms` belongs in the desktop project, not in Core.
`Classes/UiUtility.cs` exists for exactly that reason.

## Architecture

### Layers
- **UI**: `JoJosInventory/Froms/` and `JoJosInventory/Controls/` (note the `Froms` typo)
- **Business (`Bc*`)**: `JoJosInventory.Core/Classes/Bc*.cs` — thin facades over the data layer
- **Data**: `JoJosInventory.Core/Data/DbSingleton.cs` — every SQL query in the app lives here

### Construction: injectable, with a static shim for the desktop
`DbSingleton`, `LookUp` and every `Bc*` take their dependencies through a constructor, so the
web can register them in the DI container (`DbSingleton` and `Bc*` scoped, `LookUp` singleton).

Each also keeps a static `Instance` for the desktop, which is a single-user process.
**Web code must never use `.Instance`** — those static fields would be shared across concurrent
requests.

### Sessions
`BcLogin` holds the current user in the desktop. `DbSingleton.Login` does *not* write it: it
returns an `AuthenticatedUser` and the caller decides where to keep it (`BcLogin.SignIn` for the
desktop, cookie claims for the web).

### Unit of work
`DbSingleton.BeginWork()` / `CommitWork()` / `RollbackWork()` open an ambient transaction that
every command on that instance enlists in. Use it whenever a UI action writes to more than one
table — the manufacturing save touches five. It is not reentrant: one unit of work per instance.

### Response Pattern
All database methods return a `Base` object (`Classes/Base.cs`):
```csharp
public class Base {
    public bool error { get; set; }
    public string message { get; set; }
    public object objet { get; set; }  // Contains DataTable or other result data
}
```
`objet` is almost always a `DataTable`, cast at the call site.

### Navigation Flow (desktop)
1. `Login.cs` authenticates and initializes the database connection
2. `MainForm.cs` hosts the navigation menu
3. Menu buttons swap UserControls in and out of `pnMain` based on button tags

### Access Control
ACL codes come from `ACL` / `Roles_ACL_Mapping` / `Roles` / `User_Role_Mapping`, derived at login.
There are 9 codes and 2 roles (Administrator, Sales).

**The desktop only uses them to show or hide menu panels** (`MainForm.cs`) — nothing else checks
them, and every screen's data is already loaded before the check runs. The web must enforce them
per page and per endpoint.

## Database

- SQL Server database `jojosInventory`, reachable at `10.26.48.28` over ZeroTier
- Connection string is fetched from an external API and decrypted at runtime (`Login.cs`)
- Key tables: Product, RawMaterial, Order, OrderItems, ManufacturingOrder,
  ManufacturingOrderMaterial, ProductDefinition, Customers, Users

### Soft Delete Pattern
Most tables use `IsDelete` or `IsDeleted` flags instead of hard deletes. **Filter on them** —
forgetting to is an easy way to double-count or to "find" duplicates that are just deleted rows.

### Inventory invariants
- `RawMaterial.AmountLocked` = material reserved by open manufacturing orders, and must equal
  the sum of that order's rows in `ManufacturingOrderMaterial`
- Available raw material is `CurrentAmount - AmountLocked`
- Reserve and release must always come from the same source. Never recompute a release from the
  current `ProductDefinition` — the recipe may have changed since the order was created

`scripts/` holds the database migrations and repair scripts; read `scripts/README.md` first,
the execution order matters.

## Web app

```bash
dotnet run --project JoJosInventory.Web       # http://localhost:5208
```

Blazor Server with a global interactive render mode. Login and logout are **minimal-API
endpoints**, not Blazor pages (`Endpoints/AuthEndpoints.cs`): writing the auth cookie needs a
live `HttpContext`, which only exists under static rendering, but the layout needs
interactivity for MudBlazor's dialog and snackbar providers.

Services are registered in `Program.cs`: `DbSingleton` and the `Bc*` **scoped** (one connection
per request), `LookUp` **singleton**. Never use `.Instance` from web code.

Every page carries `[Authorize(Policy = <acl code>)]`, and a fallback policy means a page
without one still requires sign-in. The menu is built from the claims; it is not the control.

The connection string comes from `ConnectionStrings:JoJosInventory`. If it is empty the app
falls back to the desktop's fetch-and-decrypt, logs a warning, and should not be left that way
on a server — that path uses a cleartext HTTP endpoint and an AES key compiled into the binary.

**Automating MudBlazor in a browser is unreliable**: its checkboxes hide the real `<input>`, and
select popovers render outside the accessibility tree. Coordinate clicks miss them. Drive them
with `element.click()` from JavaScript, or cover the behaviour in the harness instead.

## Testing

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -i scripts\test-schema.sql   # base de prueba desechable
dotnet run --project tools\VerifyInventory
```

`tools/VerifyInventory` exercises the real `Bc*`/`DbSingleton` methods against a throwaway
LocalDB database and asserts on the inventory columns. **Run it after any change to Core.**
`scripts/test-schema.sql` is reconstructed from the code, not a production dump — good enough
for arithmetic, not a substitute for testing against a real backup.

## Module Tags Reference

| Tag | Module | Control |
|-----|--------|---------|
| Bm | Base Materials (Raw) | BaseMaterial |
| Pp | Printed Products | PrintedProductsBase |
| Co | Customer Orders | CustomerOrdersBase |
| Mo | Manufacturing Orders | ManufactureOrdersBase |
| DmBm | Damaged Base Materials | LostRawBaseIndex |
| DmPp | Damaged Printed Products | LostPrintedProducts |
| Au | Admin Users | AdminUsers |
| Cc | CRUD (Categories/Cities) | Crud |
| Cu | Customers | Customers |
| Rp | Reports | Reports |

Note the ACL code for both damaged screens is `Dm`, not `DmBm`/`DmPp` — those are button tags.
