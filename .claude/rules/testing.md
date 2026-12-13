# Testing rules

Every function added to or changed in the solution gets tests in the same change, in the `Tests/` project (xUnit + Moq). Do not finish a change while a new or changed function has no test.

## What each layer needs

| Layer | Unit tests | Integration tests |
|---|---|---|
| Repository (`Repository/`) | Yes: `Tests/Unit/Repositories/` | Yes: `Tests/Integration/Repositories/` |
| Service (`Service/`) | Yes: `Tests/Unit/Services/` | No |
| Controller and `Mapper.cs` (`WebApi/`) | Yes: `Tests/Unit/Controllers/` | No |
| DTO (`DTO/`) | Yes: `Tests/Unit/Dtos/` | No |
| Entity (`Entity/`) | Yes: `Tests/Unit/Entities/` | No |

- **At least one test per function.** Also add a test for every distinct outcome of that function: found / not found, valid / invalid, each status code a controller action can return.
- **One test class per source file**, named `<SourceFile>Tests` (`UserRepositoryTests`). Integration classes are named `<SourceFile>IntegrationTests`. When a source file gets a new function, add its tests to the existing class.
- When a function changes behavior, update its existing tests so they describe the new behavior. Do not delete a test only to make it pass.

## How to write them

- **Repository unit tests:** a fresh in-memory database per test with `InMemoryContextFactory.Create()`.
- **Repository integration tests:** inherit `IntegrationTestBase`, mark the class `[Trait("Category", "Integration")]`, and seed with `SeedAsync`. They run against a temporary LocalDB database inside a rolled-back transaction. Never point a test at the school database.
- **What belongs in integration tests:** behavior the in-memory provider does not reproduce, such as case-insensitive text search, SQL translation of LINQ, identity keys, foreign keys, required columns and `money` precision.
- **Service tests:** mock the repository interfaces with Moq.
- **Controller tests:** mock the services with Moq and use the real AutoMapper profile from `MapperFactory.Create()`. Assert the result type (`OkObjectResult`, `NotFoundResult`, `CreatedAtActionResult`...) and the returned DTO.
- **Test data:** build entities with `TestData` and validate DTOs with `DtoValidator`. Extend these helpers instead of copying setup code between test classes.
- **Test names:** `Method_Condition_ExpectedResult` (`Put_UnknownId_ReturnsFalse`). Arrange / act / assert, one behavior per test.

## Before finishing

Run `dotnet test Tests/Tests.csproj` and make sure everything passes. If a new test reveals a bug in existing code, report it, and fix it only if the fix is small and clearly correct.
