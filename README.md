# Restaurant Management System API

A RESTful Web API built with ASP.NET Core (.NET 10) following **Clean Architecture** principles, CQRS with MediatR, FluentValidation, functional error handling with LanguageExt (`Option<T>`, `Either<L, R>`), PostgreSQL persistence via EF Core, and isolated integration tests using Testcontainers.

---

## Domain Theme & Role Mapping

**Chosen Theme:** Restaurant Menu & Dish Management System.

| Requirement Role | Project Entity / Type | Description |
| :--- | :--- | :--- |
| **Main entity** | `Dish` (`/dishes`) | Represents a restaurant dish with `Title` (unique), `Description`, `Price`, `WeightGrams`, `IsVegetarian`, `Category`, `CreatedAt`, `UpdatedAt`, `Attributes`, ingredients, and images. |
| **Group entity** | `Ingredient` (`/ingredients`) | Represents a culinary ingredient with a unique `Name` and `CreatedAt`, linked many-to-many with dishes. |
| **Link entity** | `DishIngredient` | Join table with a composite primary key `(DishId, IngredientId)` and no surrogate key. |
| **Attachment entity** | `DishImage` | Represents an uploaded dish photo (`Id`, `OriginalName`, `DishId`), stored via `IFileStorage` at `{dishId}/{imageId}{extension}`. |
| **Attributes (Value Object)** | `DishAttributes` | Owned value object stored as a single `jsonb` column containing `Calories`, `CookingTimeMinutes`, and `SpicyLevel`. |

---

## Architecture & Tech Stack

* **Solution Structure:**
    * `src/Domain` — entities, strongly-typed IDs (`record` wrapping `Guid`), and value objects (no external dependencies).
    * `src/Application` — MediatR commands/queries, FluentValidation validators, `ValidationBehaviour` pipeline, error hierarchies, and service interfaces.
    * `src/Infrastructure` — EF Core `ApplicationDbContext` (`snake_case` naming, UTC converters, `jsonb` mapping), repositories, queries, migrations, and external service implementations.
    * `src/Api` — REST controllers, explicit DTO mapping, global error-to-HTTP mapping, `ValidationExceptionFilter`, OpenAPI/Swagger UI, and CORS.
    * `tests/Tests.Common`, `tests/Tests.Data`, `tests/Api.Tests.Integration` — xUnit integration tests backed by PostgreSQL in Docker via Testcontainers and an in-memory notification test double.

---

## API Endpoints

* `POST /ingredients` — Create a new ingredient (`201`, `400`, `409`).
* `GET /ingredients/{id}` — Get an ingredient by ID (`200`, `404`).
* `GET /dishes` — List all dishes including assigned ingredients and images (`200`).
* `GET /dishes/{id}` — Get a dish by ID (`200`, `404`).
* `POST /dishes` — Create a dish with ingredient IDs and optional attributes, triggering a notification (`201`, `400`, `404`, `409`).
* `PUT /dishes` — Update dish details and re-sync ingredient links inside a single database transaction (`200`, `400`, `404`, `409`).
* `DELETE /dishes/{id}` — Delete a dish and cascade-delete its ingredient links and images (`204`, `404`).
* `POST /dishes/{id}/images` — Upload a dish image via `multipart/form-data` (`201`, `400`, `404`).

---

## How to Run Locally

### Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* PostgreSQL 15+ running locally (default connection string in `src/Api/appsettings.json` expects `Host=localhost;Port=5432;Database=RestaurantDb;Username=postgres;Password=postgres`)

### Steps
1. Clone the repository and navigate to the solution root:
   ```bash
   git clone [https://github.com/daryna698/Restaurant.git](https://github.com/daryna698/Restaurant.git)
   cd Restaurant
