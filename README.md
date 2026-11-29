# Office Empire – Office Supplies Store & Intranet

An online store for office supplies with an internal management panel, built with **ASP.NET Core MVC** and **Entity Framework Core**.

University project (6th semester, 2025), designed and developed independently by **Weronika Maroszek**.

![Store](docs/screenshots/portal-store.png)

## Demo video

[![Watch the demo on YouTube](https://img.youtube.com/vi/WJxk7YjNRMw/hqdefault.jpg)](https://www.youtube.com/watch?v=WJxk7YjNRMw)

▶️ [Watch the demo on YouTube](https://www.youtube.com/watch?v=WJxk7YjNRMw) · 💼 [Project post on LinkedIn](https://lnkd.in/p/dWMYRZnm)

## Solution overview

| Project | Technology | Purpose |
|---|---|---|
| `OfficeEmpire.PortalWWW` | ASP.NET Core MVC, Bootstrap | Customer-facing online store |
| `OfficeEmpire.Intranet` | ASP.NET Core MVC, ASP.NET Core Identity | Back-office panel for staff |
| `OfficeEmpire.Data` | EF Core, SQL Server | Shared data model, `DbContext` and migrations |

### Online store (`OfficeEmpire.PortalWWW`)

- Three-level product catalogue: category → subcategory → sub-subcategory
- Product lists and product detail pages
- Promotions page
- Checkout that saves the customer and the order in the database
- Navigation built with reusable view components (category menu, subcategory menu, breadcrumbs, promotions list)
- Page content managed from the intranet (CMS tables)
- Cart and favourites buttons are UI prototypes (no persistence yet)

![Product details](docs/screenshots/portal-product.png)

### Intranet (`OfficeEmpire.Intranet`)

- Staff dashboard with news, notices and upcoming events
- CRUD management for products, categories, subcategories, sub-subcategories, inventory, suppliers, customers, orders, returns, complaints and promotions
- **Excel export and import** of products (ClosedXML)
- CMS: news, pages and text content displayed in the store
- Document management – file attachments upload and download
- Authentication with ASP.NET Core Identity, roles **Admin** and **Employee**, user and role management for admins

![Intranet dashboard](docs/screenshots/intranet-home.png)

![Product management](docs/screenshots/intranet-products.png)

## Data model

14 entities in two areas:

- **Store:** Product, ProductType (category), Subcategory, SubSubcategory, Inventory, Supplier, Customer, Order, ReturnProduct, Complaint, Promotion
- **CMS:** News, Side (pages), TextContent

Code First with EF Core migrations. The intranet uses a separate Identity database for users and roles.

## Tech stack

C# · .NET 8 · ASP.NET Core MVC · ASP.NET Core Identity · Entity Framework Core 9 · SQL Server (LocalDB) · Bootstrap · ClosedXML

## Getting started

Requirements: Visual Studio 2022 with the **ASP.NET and web development** workload, .NET 8 SDK, SQL Server LocalDB, SQL Server Management Studio.

1. Clone the repository and open `OfficeEmpire.sln`.
2. Restore the sample store database (products, categories, promotions, CMS content – fictional demo data): in SSMS connect to `(localdb)\mssqllocaldb`, right-click **Databases** → **Restore Database** → **Device** → **…** → **Add** → select `database/OfficeEmpireContext-2025.bak`.

   Alternatively, create an empty store database from migrations (Package Manager Console):
   ```
   Update-Database -Project OfficeEmpire.Data -StartupProject OfficeEmpire.PortalWWW -Context OfficeEmpireContext
   ```
3. Create the intranet users database from migrations:
   ```
   Update-Database -Project OfficeEmpire.Intranet -StartupProject OfficeEmpire.Intranet -Context OfficeEmpireIntranetContext
   ```
   Connection strings are in `appsettings.json` of both web projects (default `(localdb)\mssqllocaldb`).
4. Set `OfficeEmpire.PortalWWW` and `OfficeEmpire.Intranet` as startup projects (Solution → Properties → Multiple startup projects) and run.

On first start the intranet creates the Admin and Employee roles and a demo administrator account (`admin@office.com`, password in `OfficeEmpire.Intranet/Program.cs`) – for local demo use only.
