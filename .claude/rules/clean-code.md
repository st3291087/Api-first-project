# Clean code rules

Apply these to code you write or change. Do not reformat or rename unrelated code along the way; mention it instead.

## All code
- Names say what the thing is, in correctly spelled English: `isEmailTaken`, not `flag`.
- One method does one thing. Return early instead of nesting `if`s.
- Do not repeat logic that already exists: password strength lives in `IPassService`, not in a second copy.
- No magic numbers or strings. Values that may change per environment (e.g. the password strength threshold) come from configuration; fixed ones become named constants.
- Comments explain why, not what. Leave no commented-out code, unused `using`s, unused variables or template leftovers (e.g. `// For more information on enabling Web API...`).
- Keep solutions as simple as the task allows. Add no layers, packages or options that nothing uses.

## Naming (C#)
- Types, methods, properties and record parameters are `PascalCase`; locals and parameters `camelCase`; private fields `_camelCase` and `readonly`; interfaces start with `I`.
- Service and repository methods are named for intent: `GetById`, `Login`, `Update`, not only `Get`/`Post`/`Put` overloads. Controllers express HTTP verbs through attributes.
- Request and response DTOs are named `XxxDTORequest` and `XxxDTOResponse`, like `UserDTORequest` / `UserDTOResponse`. Other DTOs end with `DTO` (`OrderItemDTO`). The existing `OrderReqDTO` / `OrderResDTO` are renamed only on request.
- Existing misspelled names that map to the database or are used across layers (`Ouantity`, `IOredeRepository`, `OredeRepository`) are renamed only on request, as a separate change.

## Files
- One public class or interface per file, named like the file. The DTO records of one feature may share a file (`UserDTO.cs`, `OrderDTO.cs`).

## Layering
- Controller → Service → Repository → DbContext. A controller never uses a repository or the `DbContext` directly.
- Controllers handle HTTP only: validation results, status codes, DTO ↔ entity mapping. Business rules (password strength, totals, ownership checks) go in services.
- Repositories contain data access only, with no HTTP types and no DTOs. Pass the values needed, not a DTO such as `UserloginDTO`.
- Dependencies arrive through the constructor as interfaces; never `new` a service or repository. Every new service or repository gets an interface and a registration in `Program.cs`. Register the `DbContext` and data services as `Scoped`.

## Async, nullability and errors (C#)
- Await all I/O with async EF methods (`ToListAsync`, `FirstOrDefaultAsync`). New async methods end with `Async`. No `.Result`, `.Wait()` or `async void`.
- Nullability is honest: a method that may find nothing returns `T?`, and its caller handles null right after loading, before mapping or using the value. Do not silence warnings with `!`.
- Do not catch an exception only to hide it.
- Leave the build with no new warnings.

## Controllers and HTTP
- Routes, methods, status codes and request/response shapes follow `rest-api.md`.
- Validate input with data annotations on request DTOs; `[ApiController]` returns 400 automatically.

## Logging
- Use `ILogger<T>`, not `Console.WriteLine`.
- Use structured templates: `logger.LogInformation("User {Email} registered", email)`, not string interpolation.
- Never log passwords or other sensitive data.

## JavaScript (`WebApi/wwwroot`)
- `const` by default, `let` when reassigned, never `var` or an undeclared variable.
- Functions and variables are `camelCase`. A function called from an HTML `onclick` is renamed in the `.js` and `.html` files together.
- Check `response.ok` or the status before reading the body. Use `throw` for errors only, not to report success.
- Put user data on the page with `textContent`, not `innerHTML`.
- Request field names must match the server's request DTO (e.g. `UserDTORequest`).

## Secrets
- No passwords, tokens, keys or credentialed connection strings in any file tracked by git, including `appsettings*.json` and `nlog.config`. Use User Secrets or environment variables.

## Formatting
- Run `dotnet format` before finishing a C# change. Use one blank line between members, not several.
