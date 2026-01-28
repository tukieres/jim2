# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build Commands

```bash
# Build the solution
dotnet build JoJosInventory.sln

# Build in Release mode
dotnet build JoJosInventory.sln -c Release

# Run the application
dotnet run --project JoJosInventory/JoJosInventory.csproj
```

## Project Overview

JoJosInventory is a Windows Forms inventory management application built with .NET 6.0. It manages printed products, raw materials (base materials), customer orders, and manufacturing orders for a printing business.

## Architecture

### Three-Layer Pattern
- **Forms/Controls (UI)**: `Froms/` and `Controls/` folders contain Windows Forms and UserControls
- **Business Classes (Bc*)**: `Classes/Bc*.cs` files handle business logic, each as a singleton
- **Data Layer**: `Data/DbSingleton.cs` is a singleton that manages all SQL Server database operations

### Key Singletons
- `DbSingleton` (`Data/DbSingleton.cs`): Central database access - all SQL queries are defined here
- `BcLogin` (`Classes/BcLogin.cs`): Holds current user session (Id, Username, Email, ACLs)
- `LookUp` (`Data/LookUp.cs`): Caches dropdown/lookup data (categories, cities, order statuses, customers)

### Response Pattern
All database methods return a `Base` object (`Classes/Base.cs`):
```csharp
public class Base {
    public bool error { get; set; }
    public string message { get; set; }
    public object objet { get; set; }  // Contains DataTable or other result data
}
```

### Navigation Flow
1. `Login.cs` authenticates user and initializes database connection
2. `MainForm.cs` hosts the main navigation menu
3. Menu buttons swap UserControls in/out of `pnMain` panel based on button tags (Bm, Pp, Co, Mo, etc.)

### Access Control
Menu visibility is controlled by ACL codes stored in `BcLogin.ACLs`. Each Panel in the menu has a Tag that is checked against the user's ACL string.

## Database

- SQL Server database named `jojosInventory`
- Connection string retrieved from external API and decrypted at runtime
- Key tables: Product, RawMaterial, Order, OrderItems, ManufacturingOrder, Customers, Users

### Soft Delete Pattern
Most tables use `IsDelete` or `IsDeleted` flags instead of hard deletes.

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
