# REST API rules

Apply these to endpoints you add or change in `WebApi/Controllers`. General code style is in `clean-code.md`. For the steps of writing an endpoint through every layer, use the `write-endpoint` skill.

## Routes
- Controllers use `[Route("api/[controller]")]` and `[ApiController]`. The controller name is the plural resource name plus `Controller`: `ProductsController` → `api/Products`.
- Paths name resources with nouns, not verbs: `GET api/Orders/5`, not `GET api/Orders/GetOrder/5`. An action that is not CRUD on a resource gets a short sub-path on its resource (`POST api/Users/login`).
- Constrain id parameters with a type: `[HttpGet("{id:int}")]`.
- Express relationships through nested routes: `GET api/Users/{userId:int}/Orders`.
- Filtering, sorting and paging go in the query string (`[FromQuery]`), never in the path or the body of a `GET`.
- Existing routes are used by `WebApi/wwwroot/*.js` (`api/Users`, `api/Users/login`, `api/Pass/ValidPass`). Rename a route only on request, and update the frontend calls in the same change.

## HTTP methods
| Method | Use | Body | Success code |
|---|---|---|---|
| `GET` | Read; no side effects | none | `200 OK` |
| `POST` | Create, or a non-idempotent action (login) | request DTO | `201 Created` with `CreatedAtAction`, or `200 OK` for actions |
| `PUT` | Replace a whole resource | full request DTO | `204 No Content` |
| `PATCH` | Partial update | only the changed fields | `204 No Content` |
| `DELETE` | Remove | none | `204 No Content` |

- `GET`, `PUT` and `DELETE` must be idempotent: repeating the request leaves the same state.
- In `PUT`/`PATCH`/`DELETE`, the id comes from the route. Request DTOs do not carry an `Id`; if one is ever present and differs from the route, return `400`.

## Status codes
- `201 Created`: return it with `CreatedAtAction`, which adds the `Location` header pointing to the new resource.
- `204 No Content`: a successful update or delete with no body. Never for a failure.
- `400 Bad Request`: invalid input. `[ApiController]` returns it automatically for failed data annotations; for business-rule failures (weak password) return `ValidationProblem` or `Problem(..., statusCode: 400)` with a clear message.
- `401 Unauthorized`: wrong login credentials. Do not say whether the email or the password was wrong.
- `404 Not Found`: a single resource with the given id does not exist, on every method that takes an id, including `PUT` and `DELETE`.
- `409 Conflict`: the request conflicts with current state, e.g. registering an email that already exists.
- `500`: only from unhandled exceptions, never returned on purpose.
- A collection endpoint returns `200 OK` with an empty array when nothing matches, not `404` or `204`.

## Requests and responses
- Endpoints accept request DTOs and return response DTOs; never entities. Responses never include passwords.
- Action signature: `public async Task<ActionResult<TResponseDto>> ActionName(...)`. Mark body parameters `[FromBody]` and query parameters `[FromQuery]` explicitly.
- JSON is camelCase (the ASP.NET Core default). Do not change the serializer naming policy, since the frontend reads `id`, `firstName` and so on.
- Keep `JsonNumberHandling.Strict` in `Program.cs`. Swagger UI cannot send `int` route values without it.
- Annotate each action with `[ProducesResponseType]` for every status code it can return, so Swagger documents it correctly.

## Errors
- Return errors as `ProblemDetails` (`Problem(...)`, `ValidationProblem(...)`, `NotFound()`), so every error has the same shape. Never as a plain string: `BadRequest("message")` sends raw text. Write `Problem(detail: "Email is already in use", statusCode: StatusCodes.Status409Conflict)` instead.
- Never send exception messages, stack traces or SQL details to the client. Log them with `ILogger` and return a generic `500`.

## Security
- Credentials and other sensitive values travel only in a `POST` body, never in the URL or query string.
- Check that the caller may access the resource before returning or changing it (e.g. a user reads only their own orders), once authentication exists.

## Existing code that differs
Known gaps in the current endpoints. Follow the rules above in new code; fix these only when asked, and update `WebApi/wwwroot/*.js` in the same change when a route or response changes.
- Route names: `api/ProductsControllers`, `api/Category` and `api/Order` should be `api/Products`, `api/Categories` and `api/Orders`.
- `POST api/Pass/ValidPass` has a verb in its path.
- `GET api/Users` and `GET api/Category` return `404` for an empty list instead of `200` with `[]`.
- Registration (`POST api/Users`) does not check for an existing email; it should return `409`.
- A weak password returns `BadRequest("not a strong password")`, a plain string instead of `ProblemDetails`.
- `GET api/Users/{id}` and `GET api/Order/{id}` use `{id}` without the `:int` constraint.
