# API / Endpoints Documentation

**Product Inventory System** - ASP.NET Core MVC (.NET 8)

## 1. Overview

The application is an **MVC web application**, not a REST API. Its endpoints are controller actions that return **HTML pages** (Razor views), **redirects**, or **Excel files**. There is no JSON API and no Swagger.

| Item | Value |
|---|---|
| Base URL (development) | `http://localhost:5004` (the port depends on `launchSettings.json`) |
| Routing | Conventional routing: `/{controller}/{action}/{id?}`; the default page is `Home/Index` (the dashboard) |
| Authentication | ASP.NET Core Identity, cookie based (login through `/Account/Login`) |
| Authorization | `[Authorize]` = any logged-in user, `[Authorize(Roles = "Admin")]` = administrators only |
| Forms | Every `POST` action uses `[ValidateAntiForgeryToken]`, so it needs the anti-forgery token that the page's form already contains |

### Access levels used in the tables

| Label | Meaning |
|---|---|
| Public | No login required |
| User | Any logged-in user (role `User` or `Admin`) |
| Admin | Only users in the `Admin` role |

### Common results

| Result | When |
|---|---|
| `200` HTML page | Successful `GET`, or a `POST` that failed validation (the form is shown again with the errors) |
| `302` redirect | After a successful `POST` (to the list page, with a success message), or an anonymous user is sent to `/Account/Login` |
| Access Denied page | A logged-in user without the `Admin` role calls an Admin action |
| `404 Not Found` | The id does not exist (or the product is soft-deleted), or an invalid report type |
| `400 Bad Request` | The `id` in the URL is different from the `Id` in the posted form |

---

## 2. Account (`AccountController`)

| Method | URL | Access | Parameters | Description |
|---|---|---|---|---|
| GET | `/Account/Register` | Public | - | Shows the registration form |
| POST | `/Account/Register` | Public | Form: `FullName`, `Email`, `Password`, `ConfirmPassword` | Creates the account, adds it to the `User` role, signs the user in and redirects to the dashboard. If adding the role fails, the account is deleted. |
| GET | `/Account/Login` | Public | Query: `returnUrl` (optional) | Shows the login form |
| POST | `/Account/Login` | Public | Form: `Email`, `Password`, `RememberMe`; Query: `returnUrl` | Signs the user in. Wrong credentials give one generic message ("Invalid email or password."). Repeated failures lock the account. Redirects to `returnUrl` (local URLs only) or the dashboard. |
| POST | `/Account/Logout` | Public (no attribute) | - | Signs the user out and redirects to the login page |
| GET | `/Account/AccessDenied` | Public | - | Page shown when a user lacks the required role |

## 3. Dashboard and errors (`HomeController`)

| Method | URL | Access | Parameters | Description |
|---|---|---|---|---|
| GET | `/` or `/Home/Index` | User | - | Dashboard: product count, units in stock, inventory value, sales of the last 30 days, low-stock / out-of-stock / expiring / expired alerts, units per category |
| GET | `/Home/Error` | Public | - | Generic error page (500) |
| GET | `/Home/HttpStatus` | Public | Query: `code` | Friendly page for a status code (for example 404) |

## 4. Products (`ProductsController`)

The controller has `[Authorize]`: every action needs a login. Actions marked **Admin** additionally need the `Admin` role.

| Method | URL | Access | Parameters | Description |
|---|---|---|---|---|
| GET | `/Products` | User | Query (`ProductListQuery`): `search`, `categoryId`, `stock` (for example `LowStock`), `minPrice`, `sort`, `desc`, `page`, `pageSize` (10 / 25 / 50). The expiry and the maximum-price filters are also part of `ProductListQuery`. | Product list: active products only, with search by name or SKU, filters, sorting and paging |
| GET | `/Products/Export` | User | Same query string as `/Products` | Downloads an **Excel (.xlsx)** file with every product the list would show (all pages) |
| GET | `/Products/LowStock` | User | - | Products whose stock is below 5 |
| GET | `/Products/Details/{id}` | User | `id` (int) | Product details; `404` if it does not exist |
| GET | `/Products/Create` | **Admin** | - | Empty product form (with the category and supplier lists) |
| POST | `/Products/Create` | **Admin** | Form (`ProductFormViewModel`): `Name`, `SKU`, `Description`, `Price`, `StockQuantity`, `CategoryId`, `SupplierId`, `ExpiryDate` | Validates and creates the product (and its initial stock movement). On success redirects to the list. |
| GET | `/Products/Edit/{id}` | **Admin** | `id` | Edit form; `404` if not found |
| POST | `/Products/Edit/{id}` | **Admin** | `id` + the same form fields (with `Id`) | Updates the product. `400` if the ids differ, `404` if not found. |
| GET | `/Products/Delete/{id}` | **Admin** | `id` | Delete confirmation page |
| POST | `/Products/Delete/{id}` | **Admin** | `id` | **Soft delete**: the product is hidden from the list, its record and history stay. If it cannot be deleted, an error message is shown on the list page. |

Validation rules for create and edit (details in the README): name required (max 100), SKU required (max 20) and unique, description max 500, price greater than 0, stock not negative, expiry date not in the past, and an expiry date is required when the category requires one (for example Grocery).

## 5. Stock (`StockController`)

The controller has `[Authorize]`.

| Method | URL | Access | Parameters | Description |
|---|---|---|---|---|
| GET | `/Stock/Movements` | User | Query: `productId` (optional), `type` (`StockMovementType`: Initial, Restock, Sale, Adjustment), `page` (default 1) | The stock ledger: every change of stock with quantity, stock after, note, user and time |
| GET | `/Stock/Restock/{id}` | **Admin** | `id` | Restock form for a product |
| POST | `/Stock/Restock/{id}` | **Admin** | Form (`StockChangeViewModel`): `Id`, `Quantity` (1 to 100000), `Note` | Adds the quantity to the stock and records a *Restock* movement. On success redirects to the product list. |
| GET | `/Stock/Sell/{id}` | User | `id` | Sale form for a product |
| POST | `/Stock/Sell/{id}` | User | Form: `Id`, `Quantity` (1 to 100000), `Note` | Removes the quantity from the stock and records a *Sale* movement. A sale larger than the current stock is rejected, so stock never goes below zero. |

## 6. Reports (`ReportsController`)

The controller has `[Authorize]`: every logged-in user can open the reports.

| Method | URL | Access | Parameters | Description |
|---|---|---|---|---|
| GET | `/Reports` | User | - | Page that lists the ready-made reports and the sales report form |
| GET | `/Reports/Download` | User | Query: `type` (`ProductReportType`, for example `LowStock`) | Downloads an **Excel** report with a *Summary* sheet and a *Products* sheet. An unknown type returns `404`. |
| GET | `/Reports/Sales` | User | Query: `from`, `to` (dates, both optional, for example `2026-12-01`) | Downloads the **sales report** (Excel): *Summary*, *Sales* and *By product* sheets. Empty dates mean all sales. |

## 7. Categories (`CategoriesController`) - Admin only

| Method | URL | Parameters | Description |
|---|---|---|---|
| GET | `/Categories` | - | List of categories |
| GET | `/Categories/Create` | - | Empty form |
| POST | `/Categories/Create` | Form (`CategoryFormViewModel`): `Name`, `RequiresExpiryDate` | Creates a category (the name is unique) |
| GET | `/Categories/Edit/{id}` | `id` | Edit form; `404` if not found |
| POST | `/Categories/Edit/{id}` | `id` + form | Updates the category |
| GET | `/Categories/Delete/{id}` | `id` | Delete confirmation |
| POST | `/Categories/Delete/{id}` | `id` | Deletes the category. If products still use it, the page is shown again with the reason. |

## 8. Suppliers (`SuppliersController`) - Admin only

| Method | URL | Parameters | Description |
|---|---|---|---|
| GET | `/Suppliers` | - | List of suppliers |
| GET | `/Suppliers/Create` | - | Empty form |
| POST | `/Suppliers/Create` | Form (`SupplierFormViewModel`): `Name`, `Phone`, `Email` | Creates a supplier (the name is unique) |
| GET | `/Suppliers/Edit/{id}` | `id` | Edit form; `404` if not found |
| POST | `/Suppliers/Edit/{id}` | `id` + form | Updates the supplier |
| GET | `/Suppliers/Delete/{id}` | `id` | Delete confirmation |
| POST | `/Suppliers/Delete/{id}` | `id` | Deletes the supplier. If products still use it, the page is shown again with the reason. |

## 9. Users (`UsersController`) - Admin only

| Method | URL | Parameters | Description |
|---|---|---|---|
| GET | `/Users` | - | List of users with full name, email, roles and whether the account is disabled |
| POST | `/Users/ToggleAdmin/{id}` | `id` (user id, string) | Promotes a `User` to `Admin`, or demotes an `Admin` back to `User`. An admin cannot change their own role. |
| POST | `/Users/ToggleLock/{id}` | `id` (user id, string) | Disables or enables an account. An admin cannot lock their own account. A disabled user is signed out the next time the cookie is validated. |

## 10. Role summary

| Area | Anonymous | User | Admin |
|---|---|---|---|
| Register, login, access denied page | Yes | Yes | Yes |
| Dashboard, product list, details, low stock, export | No | Yes | Yes |
| Stock movements, sell, reports | No | Yes | Yes |
| Create / edit / delete product, restock | No | No | Yes |
| Categories, suppliers, users | No | No | Yes |
