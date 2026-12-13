# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

ASP.NET Core Web API (.NET 10) for a simple store: users, products, categories and orders, backed by SQL Server through EF Core. It also serves a small static front end (`WebApi/wwwroot/*.html` / `*.js`) that calls the API with relative `fetch('api/...')` URLs.

## Commands

```bash
dotnet build WebApi.slnx                 # build all projects
dotnet run --project WebApi              # run (launch profiles: http, https, IIS Express)
```

- Tests (xUnit + Moq, project `Tests/`):
  ```bash
  dotnet test Tests/Tests.csproj                                   # all tests
  dotnet test Tests/Tests.csproj --filter "Category!=Integration"  # unit only
  dotnet test Tests/Tests.csproj --filter "Category=Integration"   # integration only (needs SQL Server LocalDB)
  dotnet test Tests/Tests.csproj --filter "FullyQualifiedName~UsersControllerTests.Put_UnknownUser_ReturnsNotFound"  # one test
  ```
  - `Tests/Unit/<Layer>/` has one test class per source file. Repositories use the EF Core InMemory provider (`Helpers/InMemoryContextFactory`), and services and controllers mock their dependencies with Moq. Controllers use the real AutoMapper profile (`Helpers/MapperFactory`).
  - `Tests/Integration/Repositories/` runs the repositories against a temporary LocalDB database per test class (`LocalDbFixture`), with each test inside a rolled-back transaction. The InMemory provider compares strings case-sensitively, unlike SQL Server, so case-sensitivity and SQL translation belong in integration tests.
- No linter is configured.
- When the app is running from Visual Studio / IIS Express, `WebApi/bin` is locked and `dotnet build` fails with MSB3027 copy errors. To check that the code compiles, build to another folder: `dotnet build WebApi/WebApi.csproj -o <some-temp-dir>`.
- Swagger UI is at `/swagger` and the OpenAPI document at `/openapi/v1.json`. Both are enabled only in the `Development` and `School` environments.

## Environments and configuration

- `Program.cs` reads the connection string `ConnectionStrings:school`. Only `appsettings.School.json` defines it, so the database works only in the `School` environment (the IIS Express profile). The `http`/`https` profiles run as `Development`, which has no usable connection string.
- `passwordstring` (min zxcvbn score, read as `PasswordString`, default 3) is set per environment.
- Logging uses NLog (`WebApi/nlog.config`): Info and above go to a JSON file under `M:\temp\`, and Error and above are emailed.

## Database MCP (Data API builder)

`.mcp.json` registers a `dab` stdio MCP server (Microsoft Data API builder 2.x, `dotnet tool install -g Microsoft.DataApiBuilder`). It reads `dab-config.json`, which points at the same `MyStoreDB1` database. The five tables are exposed **read-only** to the `anonymous` role, and `Users.Password` is excluded. To change exposure use `dab add` / `dab update`, then check with `dab validate --config dab-config.json`.

## Architecture

Layered solution. Each layer is a separate project, and dependencies flow downward:

```
WebApi (controllers, AutoMapper profile, DI)  ->  Service  ->  Repository  ->  Entity
                      \______________ DTO ______________/
```

- **Entity**: EF Core Power Tools–scaffolded models (`Entity/Models`, `#nullable disable`). The `DbContext` class `Project_APIContext` is in namespace `Entity.Models` but its file is in the **Repository** project. Model config lives in `OnModelCreating` there (column names such as `ID`, `UserID`).
- **Repository**: one repo per aggregate, each with an interface (`IUserRepository`, `IProductRepository`, `ICategoryRepository`, `IOredeRepository`; note the "Orede" spelling). They use the `DbContext` directly, async.
- **Service**: thin pass-throughs over the repositories, plus `PassService`, which scores password strength with `zxcvbn-core`.
- **DTO**: C# `record` types (positional constructors). `DTO.csproj` is a console-app template and contains a stray `Program.cs`.
- **WebApi**: controllers map between entities and DTOs with AutoMapper. All maps are in one profile, `WebApi/Mapper.cs` (`UserMappingProfile`). Records map through constructor parameters, so computed fields use `ForCtorParam` (for example `ProductDTO.CategoryName`).
- DI registration is all in `Program.cs`. Repositories, services **and the DbContext** are registered as `Transient`. Every new repository or service must be added there.

## Conventions and gotchas

- Methods are named after HTTP verbs, not intent: `Get`, `Get(id)`, `Post`, `Put`. Login is `Post(UserloginDTO)` in the user service and repository.
- `Ouantity` (not `Quantity`) is the real column and property name on `OrderItem` and `OrderItemDTO`. Keep the spelling, because the JSON field is `ouantity`.
- `UserDTOResponse` exposes a lowercase `id`, and the front end reads `currentUser.id` from `sessionStorage`.
- `Program.cs` sets `JsonNumberHandling.Strict` on `ConfigureHttpJsonOptions`. Without it, .NET 10 OpenAPI describes `int` route parameters as `["integer","string"]`, and Swagger UI then rejects `{id}` with "Required field is not provided".
- Order and OrderItem keys are database-generated. Do not add `ValueGeneratedNever()` back when re-scaffolding, or inserting a new order breaks.
- Product filtering (`ProductRepository.Get`) builds the query from optional `name`/`desc`/`minPrice`/`maxPrice`/`categoryIds` arguments, orders by price, and includes `Category`.
