---
name: write-endpoint
description: Write or fix a REST endpoint in this ASP.NET Core project, through every layer (DTO, repository, service, AutoMapper, controller, DI). Use when adding, changing or reviewing a controller action, route or API resource, e.g. "add an endpoint", "תוסיפי נקודת קצה", "תכתוב endpoint", "GET/POST/PUT/DELETE ל...".
---

# Write or fix a REST endpoint

An endpoint touches every project in the solution. Work through the steps in order and skip a step only when that layer already has what you need. The rules in `.claude/rules/rest-api.md` (routes, methods, status codes) and `.claude/rules/clean-code.md` apply throughout.

## 0. Read before writing

- Read the existing files of the resource in every layer: DTO, repository and its interface, service and its interface, the maps in `WebApi/Mapper.cs`, the controller, and the registrations in `WebApi/Program.cs`.
- Reuse what exists and change only what the endpoint needs.
- If the request leaves a business rule open (who may call it, what counts as a duplicate, what happens to related rows on delete), ask before writing.

## 1. Design the contract

Before writing code, write down:
- method and route, e.g. `GET api/Orders/{id:int}`
- request DTO and response DTO
- every status code the action can return, and when

Use this table as the default for a resource (example: categories):

| Action | Route | Success | Failure |
|---|---|---|---|
| List | `GET api/Categories` | 200, `[]` when empty | |
| One | `GET api/Categories/{id:int}` | 200 | 404 |
| Create | `POST api/Categories` | 201 with `CreatedAtAction` | 400 invalid, 409 duplicate |
| Update | `PUT api/Categories/{id:int}` | 204 | 400, 404 |
| Delete | `DELETE api/Categories/{id:int}` | 204 | 404 |

Check the "Existing code that differs" section of `rest-api.md`. If the endpoint is one of those, fix only what was asked.

## 2. DTO (`DTO/<Feature>DTO.cs`)

- Positional `record`s named `XxxDTORequest` (in) and `XxxDTOResponse` (out). The records of one feature share a file.
- The request DTO has no `Id`. The response DTO has `Id` and never `Password`.
- Validate input with data annotations on record parameters: `[Required]`, `[EmailAddress]`, `[StringLength]`.
- `[Required]` on a non-nullable `int`, `double` or `decimal` does not catch a missing value: it silently becomes 0. For ids and quantities add a range: `[Required, Range(1, int.MaxValue)] int ProductId`.
- Property names that the frontend reads (`id`, `firstName`) must not change. JSON is camelCase.

```csharp
public record CategoryDTORequest([Required, StringLength(50)] string CategoryName);
public record CategoryDTOResponse(int Id, string CategoryName);
```

## 3. Entity and DbContext

- Entities in `Entity/Models` are scaffolded by EF Core Power Tools. Do not hand-edit them; re-scaffolding overwrites changes. If you need an extra member, add it in a separate `partial class` file.
- Table and column configuration is in `OnModelCreating` in `Repository/Project_APIContext.cs`.
- Keys of `Order` and `OrderItem` are database-generated. Do not add `ValueGeneratedNever()`.

## 4. Repository (`Repository/`)

- Add the method to the interface (`I<Name>Repository`) and to the class.
- Data access only. Take entities or plain values as parameters, never DTOs.
- Use async EF methods.
- Load every related entity the response DTO shows, or its field is silently null:
  - `.Include(p => p.Category)`
  - `.Include(o => o.OrderItems).ThenInclude(i => i.Product)`
- Report "not found" to the caller:
  - a read returns `T?` (`FindAsync` / `FirstOrDefaultAsync`)
  - an update or delete returns `bool`
- Update pattern: load the existing entity, copy the new values onto it, save. Do not call `Update` on a detached entity, because it throws for an unknown id.

```csharp
public async Task<bool> Put(int id, User userToUpdate)
{
    User? existingUser = await _dbContext.Users.FindAsync(id);
    if (existingUser == null)
        return false;

    userToUpdate.Id = id;
    _dbContext.Entry(existingUser).CurrentValues.SetValues(userToUpdate);
    await _dbContext.SaveChangesAsync();
    return true;
}

public async Task<bool> Delete(int id)
{
    Category? category = await _dbContext.Categories.FindAsync(id);
    if (category == null)
        return false;

    _dbContext.Categories.Remove(category);
    await _dbContext.SaveChangesAsync();
    return true;
}
```

## 5. Service (`Service/`)

- Add the method to the interface (`I<Name>Service`) and to the class.
- Business rules go here: uniqueness checks (email already in use), totals, ownership. The password strength check uses `IPassService`.
- Take and return entities or plain values, never DTOs or HTTP results. Return what the controller needs to choose a status code: `T?`, `bool`, or a small result record.

## 6. AutoMapper (`WebApi/Mapper.cs`)

- All maps go in `UserMappingProfile`. Add one map per direction that is used: reading needs `Entity → XxxDTOResponse`, writing needs `XxxDTORequest → Entity`.
- A nested DTO needs its own map, e.g. `CreateMap<OrderItem, OrderItemDTO>()` for `OrderResDTO.OrderItems`.
- Records are built through their constructor. When a constructor parameter has no matching source member, use `ForCtorParam`:

```csharp
CreateMap<Product, ProductDTO>()
    .ForCtorParam(nameof(ProductDTO.CategoryName), opt => opt.MapFrom(src => src.Category.CategoryName));
```

## 7. Controller (`WebApi/Controllers/`)

- `[Route("api/[controller]")]` and `[ApiController]`. A new controller uses the plural resource name.
- Thin: map, call the service, choose the status code. No `DbContext`, no business logic.
- Dependencies come through the constructor as interfaces: the service, `IMapper`, and `ILogger<T>` when logging.
- `[ApiController]` already returns 400 for an invalid DTO. Do not check `ModelState`.
- Check for not-found before mapping. Declare every status code with `[ProducesResponseType]`.
- Errors use `ProblemDetails` (`NotFound()`, `ValidationProblem`, `Problem(detail:, statusCode:)`), never a plain string.
- Return a record, never a tuple: tuple fields serialize as `{}`. For a paged list return a record such as `PagedDTOResponse<T>(IEnumerable<T> Items, int TotalCount)`.
- If the POST response shows related data (e.g. `CategoryName`), read the created entity back through the service's get-by-id after adding, so that `Include` loads it.

```csharp
[HttpGet("{id:int}")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult<CategoryDTOResponse>> Get(int id)
{
    Category? category = await _categoryService.Get(id);
    if (category == null)
        return NotFound();

    return Ok(_mapper.Map<Category, CategoryDTOResponse>(category));
}

[HttpPost]
[ProducesResponseType(StatusCodes.Status201Created)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status409Conflict)]
public async Task<ActionResult<CategoryDTOResponse>> Post([FromBody] CategoryDTORequest request)
{
    Category? created = await _categoryService.Post(_mapper.Map<CategoryDTORequest, Category>(request));
    if (created == null)
        return Problem(detail: "Category already exists", statusCode: StatusCodes.Status409Conflict);

    CategoryDTOResponse response = _mapper.Map<Category, CategoryDTOResponse>(created);
    return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
}

[HttpDelete("{id:int}")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult> Delete(int id)
{
    bool deleted = await _categoryService.Delete(id);
    if (!deleted)
        return NotFound();

    return NoContent();
}
```

## 8. DI (`WebApi/Program.cs`)

Register every new interface and class pair:

```csharp
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
```

## 9. Frontend

If `WebApi/wwwroot/*.js` (`Home.js`, `UserDetails.js`) calls this route, update the `fetch` URL, the method, the body field names and the status handling in the same change. Check `response.ok` before reading the body.

## 10. Tests

Add tests for every new or changed function, following `.claude/rules/testing.md`: unit and integration tests for repository functions, and unit tests for the other layers. Run `dotnet test Tests/Tests.csproj`.

## 11. Verify

A missing DI registration or AutoMapper map compiles and fails only at runtime, so a successful build is not enough. Call the endpoint.

1. **Build.** Visual Studio / IIS Express usually locks `WebApi/bin`, so build to a temporary folder:
   `dotnet build WebApi/WebApi.csproj -o <temp-dir>`
2. **Run** that build in the `School` environment, the only one with a connection string, on a free port:
   - PowerShell: `$env:ASPNETCORE_ENVIRONMENT="School"`
   - then `dotnet <temp-dir>/WebApi.dll --urls http://localhost:5199`, run from the `WebApi` folder
3. **Call every status code** the contract lists: the success case, an id that does not exist, and an invalid body. Check the response body as well as the status code.
4. **POST, PUT and DELETE change the real database.** Calls that fail before writing (404 with an id that does not exist, 400 with an invalid body) are safe. Ask before calling them with valid data.
5. **Check Swagger:** `/openapi/v1.json` should describe route ids as `"type": "integer"` and list the declared response codes.
6. **Stop the test process.** In the report, say what was tested and what was not.

If this fixed an entry in the "Existing code that differs" section of `.claude/rules/rest-api.md`, remove that entry.

## Review checklist

- [ ] Existing files of the resource read; nothing duplicated
- [ ] Route, method and status codes match `rest-api.md` and the table above
- [ ] DTOs are `XxxDTORequest` / `XxxDTOResponse`; numeric ids and quantities have `Range`
- [ ] No entity, tuple or password in any response
- [ ] Every related entity the response shows is loaded with `Include` / `ThenInclude`
- [ ] Not-found checked before mapping; no `404` for an empty list
- [ ] Errors are `ProblemDetails`, not plain strings
- [ ] Interface, class, AutoMapper map (nested ones too) and DI registration added for every new piece
- [ ] Frontend updated if the route or response changed
- [ ] Tests added per `testing.md` (repository: unit + integration; other layers: unit) and `dotnet test` passes
- [ ] Build passes with no new warnings; the endpoint was called; untested paths are reported
