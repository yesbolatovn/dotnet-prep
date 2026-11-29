# ASP.NET Core practical tasks

Edit only the files in `Exercises/`. Compare with `Solutions/` after you have tried.

```bash
cd api
dotnet run -- test              # check all your tasks
dotnet run -- test stores       # one task: stores | values | orders
dotnet run -- test --solution   # see the reference solutions pass
dotnet run                      # start your API on http://localhost:5080 for curl
```

Time yourself: interview platforms usually give 30-45 minutes per task.

> Tasks 1 and 2 are **reconstructed from your short summary** of earlier exercises. The original
> statements are not here, so header names, models and validation rules are my assumptions.

---

## Task 1 - Stores API (about 40 min)

File: `Exercises/StoresController.cs`. Models and repository: `Shared/Stores.cs`.

Every endpoint requires the header `X-Country-Code`.

| Situation | Status |
|---|---|
| Header missing or blank | 401 |
| Header is not one of `US`, `GB`, `DE`, `KZ` (case-insensitive) | 403 |

**GET /stores** -> 200 with the stores of that country.

**GET /stores/{id}** -> 404 if there is no such store, 403 if it belongs to another country, else 200.

**POST /stores/{id}/customers** with body `{ "name": "...", "email": "..." }`
1. Header checks as above.
2. 400 if name is blank or email is invalid.
3. 404 / 403 for the store, as above.
4. 400 if this store already has a customer with that email.
5. Otherwise create it and return 200 with the customer.

A valid email here means: no whitespace, exactly one `@`, something before it, and after it a
domain with at least one dot and no empty parts.

**Minimal repository calls.** Do not touch the repository when the header or body is already wrong.
Never load the same thing twice. The tests count the calls.

## Task 2 - Sorted, paginated /values (about 25 min)

File: `Exercises/ValuesController.cs`. Data: `IValueRepository.GetAll()`.

**GET /values?page=1&count=10&order=asc**

- Defaults: `page=1`, `count=10`, `order=asc`.
- `page` >= 1, `count` from 1 to 100, `order` is `asc` or `desc` (case-insensitive). Otherwise 400.
- Response header `X-TOTAL-COUNT` = total number of values **before** paging.
- A page past the end returns 200 with `[]`.
- Body is a JSON array of integers.

## Task 3 - Orders: CRUD, DI lifetime, middleware (about 45 min)

File: `Exercises/Orders.cs`.

| Endpoint | Behaviour |
|---|---|
| `POST /orders` `{ "customer": "Ann", "amount": 10.5 }` | 201 + `Location: /orders/{id}` + the order. 400 if customer is blank or amount <= 0 |
| `GET /orders/{id}` | 200 or 404 |
| `POST /orders/{id}/pay` | 200 with `isPaid: true`; 404 if missing; 409 if already paid |
| `DELETE /orders/{id}` | 204 or 404 |

- Orders must survive between requests (choose the right DI lifetime) and ids must stay unique
  under parallel requests.
- Write a middleware: every response has an `X-Request-Id` header. Reuse the request's value if it
  sent one, otherwise generate one.

## Questions an interviewer may ask afterwards

1. Why 401 for one case and 403 for another?
2. Where would the country check live if 20 endpoints needed it? (middleware, filter, policy)
3. What does `[ApiController]` do automatically, and how can it change your status code order?
4. Is "check duplicate, then insert" safe with two parallel requests? How do you really fix it?
5. For pagination over a database, where must `OrderBy`, `Skip` and `Take` run?
6. Offset vs keyset pagination?
