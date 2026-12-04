# Product Inventory System

A store inventory web app built with **ASP.NET Core MVC (.NET 8)**, **EF Core (Code First, SQL Server)**,
**ASP.NET Core Identity** (role-based authorization), the **Repository pattern**, **Dependency Injection**
and an **N-tier** layout.

## Features

* **Dashboard**: product count, units in stock, inventory value, sales of the last 30 days, low-stock / out-of-stock /
  expiring / expired alerts, units per category, latest stock movements
* **Products**: CRUD with **soft delete**, search by name / SKU, paging (10 / 25 / 50 per page), filters (category, stock level, expiry, price range)
  and sorting (click a column header)
* **Excel export** (.xlsx): export the product list exactly as filtered and sorted (all pages), or download one of the ready-made
  **Reports** (in stock, low stock, out of stock, expired / expiring, full inventory). Every file has a *Summary* sheet and a *Products* sheet. The **Sales report** (sold products, by date range) has *Summary*, *Sales* and *By product* sheets
* **Categories** and **Suppliers** managed from the UI (tables, not hard-coded values)
* **Stock ledger**: every change of a product's stock is recorded as a *stock movement*
  (Initial, Restock, Sale, Adjustment) with the quantity, the stock after it, a note, the user and the time
* **Sales**: selling removes items from stock and can never push stock below 0. A sale is a stock movement of type *Sale*, so the **Sales report** (Excel) is built from the stock ledger: every sale in a period, totals and average, sales per category and per day, and best-selling products with the stock left
* **Concurrency protection**: two people changing the same product's stock at the same moment cannot overwrite each other
* **Low stock** page (stock below 5) and **expiry** flags (expired / expiring within 30 days)
* **Authentication & authorization** with ASP.NET Core Identity: register, login, logout, access denied page
* **User management** for admins: promote / demote, disable / enable accounts

## Roles

| Action | Anonymous | User | Admin |
|---|---|---|---|
| Dashboard, products, details, low stock, stock movements, reports and Excel export | - (redirected to login) | yes | yes |
| Sell (record a sale) | - | yes | yes |
| Create / Edit / Delete products, Restock | - | no (Access Denied) | yes |
| Manage categories and suppliers | - | no | yes |
| Manage users | - | no | yes |

Every account created from the **Register** page gets the `User` role. The first `Admin` account is created
at startup from configuration (see *Getting started*).

## Solution structure

| Project | Layer | Contains |
|---|---|---|
| `ProductInventory.DAL` | Data Access | Entities (`Product`, `Category`, `Supplier`, `StockMovement`, `ApplicationUser`), `AppDbContext` (Identity), Fluent API configurations, repositories (`Product`, `Category`, `Supplier`, `StockMovement`, `Dashboard`), migrations |
| `ProductInventory.BLL` | Business Logic | Services (`ProductService`, `StockService`, `CategoryService`, `SupplierService`, `DashboardService`), ViewModels (with validation attributes), `NotInThePastAttribute`, `ServiceResult`, mappings |
| `ProductInventory.PL` | Presentation | MVC controllers (`Home`, `Products`, `Stock`, `Categories`, `Suppliers`, `Users`, `Account`), Razor views, `Program.cs`, `IdentitySeed`, `CatalogSeed`, client-side script |

Dependencies go one way: `PL -> BLL -> DAL`. Controllers talk to services only (the one exception is `UsersController`,
which uses Identity's `UserManager` directly, like `AccountController`).

## Data model

```
Category 1 ---- * Product * ---- 0..1 Supplier
                    |
                    1
                    |
                    * StockMovement
```

* `Category.RequiresExpiryDate`: products of such a category (e.g. Grocery) must have an expiry date.
* `Product.StockQuantity` is the current stock; `StockMovement` rows explain how it got there.
  `StockMovement.Quantity` is signed (negative for sales) and `StockAfter` is the running stock.
* `Product.RowVersion` is a concurrency token.
* A category or supplier that is still used by products cannot be deleted.

## Getting started

**Requirements:** .NET 8 SDK and SQL Server (or SQL Server Express / LocalDB).

1. **Connection string.** Edit `DefaultConnection` in `ProductInventory.PL/appsettings.json` so it points to your SQL Server instance
   (use the server name shown in SSMS).

2. **Create the database** (Package Manager Console: *Default project* = `ProductInventory.DAL`, *Startup project* = `ProductInventory.PL`).
   If the repository has no `Migrations` folder in `ProductInventory.DAL` yet, create the first migration:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```
   or from a terminal in the solution folder:
   ```bash
   dotnet ef migrations add InitialCreate --project ProductInventory.DAL --startup-project ProductInventory.PL
   dotnet ef database update --project ProductInventory.DAL --startup-project ProductInventory.PL
   ```
   If you already have a database from an older version of this project, drop it first (`Drop-Database` or delete it in SSMS).

3. **Set the admin password** (it is never stored in the repository). Optionally change `SeedAdmin:Email` / `SeedAdmin:FullName` in `appsettings.json`:
   ```bash
   cd ProductInventory.PL
   dotnet user-secrets set "SeedAdmin:Password" "Admin123"
   ```
   The password must satisfy the Identity rules: at least 6 characters, with a digit and a lowercase letter.

4. **Run** `ProductInventory.PL` (F5 or `dotnet run --project ProductInventory.PL`) and log in with the admin email and password.

### What happens at startup

* `IdentitySeed` creates the `Admin` and `User` roles and the admin account. If an account with the `SeedAdmin:Email`
  address already exists (for example it registered normally), it is promoted to `Admin` instead. If `SeedAdmin:Password`
  is missing, the app still runs but no admin is created and a warning is logged.
* `CatalogSeed` creates the default categories (Electronics, Grocery, Clothing, Stationery, Other) when the Categories table is empty.
* When `SeedDemoData` is `true` **and the Products table is empty**, it also adds sample suppliers, 13 products and their
  stock history, so the dashboard has something to show. It is `true` in `appsettings.Development.json` and `false` in
  `appsettings.json`. Set it to `false` in the Development file if you want to start with an empty catalogue.

## How the layers work together

* A repository is the only place that queries the database through `AppDbContext`. Services hold the business rules and
  receive repositories in their constructors. Controllers receive services.
* Everything is registered in `Program.cs`, the composition root (scoped lifetime = one DbContext per HTTP request):
  ```csharp
  builder.Services.AddScoped<IProductRepository, ProductRepository>();
  builder.Services.AddScoped<IProductService, ProductService>();
  // ...and the same for categories, suppliers, stock movements and the dashboard
  ```
* **Stock changes** always go through a service (`StockService`, or `ProductService` when a product is created / edited).
  The service changes `StockQuantity` and adds a `StockMovement` to the same product; one `SaveChanges` stores both in one
  transaction. If someone else changed the product in the meantime, the database rejects the save
  (`RowVersion` check) and the user sees a message to try again.

## Where each validation rule is enforced

| Rule | Client side | Server side | Database |
|---|---|---|---|
| Name required, max 100 | unobtrusive (from attributes) | `[Required]`, `[StringLength(100)]` on `ProductFormViewModel` | `nvarchar(100) NOT NULL` |
| SKU required, max 20 | unobtrusive | `[Required]`, `[StringLength(20)]` | `nvarchar(20) NOT NULL` |
| SKU unique | - | `ProductService.CheckBusinessRulesAsync`; a race condition is caught as `DuplicateSkuException` | unique index `IX_Products_SKU` |
| Price > 0 | unobtrusive | `[Range(0.01, ...)]` | `decimal(18,2)` + check constraint `CK_Products_Price` |
| StockQuantity >= 0 | unobtrusive | `[Range(0, int.MaxValue)]` | check constraint `CK_Products_StockQuantity` |
| Category must exist | `[Required]` | `ProductService` (category lookup) | foreign key |
| ExpiryDate not in the past | `product-form.js` (`notinthepast`) | `NotInThePastAttribute` (BLL) | - |
| **Category requires ExpiryDate** | `product-form.js` (`requiredforcategory`, reads `data-requires-expiry` from the selected option) | `ProductService.CheckBusinessRulesAsync` | - (depends on another table, so the service enforces it) |
| Sale quantity <= current stock | `max` attribute on the input | `StockService.SellAsync` | check constraint `CK_Products_StockQuantity` |
| Restock / sale quantity 1..100000 | unobtrusive | `[Range(1, 100000)]` on `StockChangeViewModel` | - |
| Movement quantity <> 0, stock after >= 0 | - | services | check constraints on `StockMovements` |
| Category / supplier name unique | - | `CategoryService` / `SupplierService` | unique indexes |
| Password policy | unobtrusive | Identity options in `Program.cs` (min 6, digit, lowercase) | - |

## Sales report

Open **Reports** in the menu, pick the dates (default: the last 30 days, leave them empty for all sales) and press *Download Excel*.

| Sheet | Contains |
|---|---|
| Summary | period, number of sales, units sold, revenue, average sale, different products sold, sales per category, sales per day |
| Sales | one row per sale: date, SKU, product, category, quantity, unit price, total, sold by, note (with filter buttons and a totals line) |
| By product | best sellers first: number of sales, units sold, revenue and the stock that is left (red when low) |

* The unit price is the price **at the time of the sale**; changing a product's price later does not change old sales.
* Stock movements are stored in UTC. The report uses your local calendar: the dates you pick are local days and the times shown are local time.

## Notes
* Soft-deleted products keep their SKU, so the SKU cannot be reused (the unique index still applies). Their stock history is kept.
* The demo data contains one product that is already expired, so the "Expired" alert has something to show. The form does
  not allow creating expired products.
* The UI loads Bootstrap and jQuery from a CDN (internet connection required in the browser).
