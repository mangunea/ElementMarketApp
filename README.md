# Element Marketplace

A web app where users sell and buy periodic-table elements.

**Authors:** Alessandra Mangune and Maxime Aubin

## What it does

- **Accounts:** register and log in. Login is required to sell, buy or chat.
- **Sell an element:** pick an element, set a price within that element's minimum and maximum, and set a quantity.
- **Currently selling:** shows all active listings. A listing disappears when its quantity reaches zero.
- **Buy an element:** search by atomic number or click the interactive periodic table. Each result shows its price and quantity. A seller may buy their own listing.
- **My purchases:** shows everything the logged-in user has bought.
- **Chat:** each listing has its own buyer and seller chat. Prices are static, so there is no negotiation.
- **Chemical formula search:** enter a formula such as `H2O` and the app buys 2 H and 1 O. The purchase is all-or-nothing: if any element is unavailable, nothing is bought.
- **Web API:** JSON endpoints for elements, listings, purchases, chat and formulas.

## Tech stack

| Area | Technology |
|---|---|
| Web framework | ASP.NET Core MVC (.NET 10) |
| Front end | Razor views, Bootstrap 5.3, jQuery |
| API | ASP.NET Core Web API (JSON) |
| Data access | Entity Framework Core (code first, migrations) |
| Database | SQLite (see note below) |
| Authentication | ASP.NET Core Identity |
| Tests | NUnit with the EF Core in-memory provider |
| Design | UML in Visual Paradigm |
| Source control | Git |

## Architecture

The app is split into layers. Controllers never touch the database directly.

```
Controllers/   MVC controllers (return views)
  Api/         Web API controllers (return JSON)
Views/         Razor views and shared layouts / partials
Services/      Business logic behind interfaces (registered with DI)
Models/        Entity classes (Element, Listing, Purchase, ChatMessage, User)
ViewModels/    Types passed between controllers and views
Data/          AppDbContext, migrations, DbInitializer (seed data)
wwwroot/       CSS, JavaScript, static files
```

**Business use cases:** sell an element, buy an element, buy by chemical formula, chat about a listing.

**Key business classes:** `ListingService`, `PurchaseService`, `ElementSearchService`, `FormulaParser`, `FormulaSearchService`, `PriceRangePolicy`.

Services return an `OperationResult` so controllers can show success or error messages without using exceptions for normal failures.

## Getting started

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 or later, or any editor with the `dotnet` CLI

### Run locally

```bash
git clone https://github.com/mangunea/ElementMarketApp
cd .\ElementMarketApp\
dotnet restore
dotnet run --project ElementMarketApp
```

On first start the app applies migrations (`Database.Migrate()`) and seeds the element table and some demo data. No manual database step is needed.

Then open the URL printed in the console, for example `https://localhost:5001`.

### Demo accounts

| Role | Email | Password |
|---|---|---|
| Seller | `seller@demo.com` | `password123` |
| Buyer | `buyer@demo.com` | `password123` |

### Run the tests

```bash
dotnet test
```

### Reset the database

Delete the `.db` file (the name is in `appsettings.json`) and run the app again. It will be recreated and re-seeded.
