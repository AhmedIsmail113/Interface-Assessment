# Employee Management and Payroll

A small application where HR manages employees, their allowances and their deductions, and everyone can see
their monthly payslip.

- **Backend:** ASP.NET Core (.NET 10), EF Core, PostgreSQL
- **Frontend:** Angular 21, TypeScript, SCSS

## Setup

You need the .NET 10 SDK, Node.js 22.12 or later (or 24), and Docker. Run all commands from the repository root.

**1. Create the local settings.** Both files are ignored by git, because they contain passwords.

```sh
cp Infrastructure/.env.example Infrastructure/.env
cp Backend/src/Payroll.Api/appsettings.Local.example.json Backend/src/Payroll.Api/appsettings.Local.json
```

Replace every `change-me` value in both files:

| Value | Rule |
|---|---|
| `POSTGRES_PASSWORD` in `.env`, and `Password` in the connection string | Must be the same |
| `SeedData:HrPassword`, `SeedData:EmployeePassword` | At least 6 characters, with an uppercase letter, a lowercase letter, a digit and a symbol. The API does not start with the example values |
| `Jwt:SigningKey` | Any random text of at least 32 characters |

**2. Start the database and the API.** The API creates the tables and the seed data by itself.

```sh
docker compose -f Infrastructure/docker-compose.yml up -d
dotnet run --project Backend/src/Payroll.Api --launch-profile http
```

**3. Start the UI** in a second terminal, then open <http://localhost:4200>.

```sh
npm ci --prefix Frontend
npm start --prefix Frontend
```

Swagger is at <http://localhost:5147/swagger>. To call protected endpoints there, log in, click **Authorize** and
paste the `Token` from the response.

### Test users

| Email | Role | Password | Can do |
|---|---|---|---|
| `hr@example.com` | HR | `SeedData:HrPassword` | Manage all employees, allowances and deductions, and see every payslip |
| `sara.ali@example.com` | Employee | `SeedData:EmployeePassword` | See only their own payslip |
| `omar.hassan@example.com` | Employee | `SeedData:EmployeePassword` | See only their own payslip |

The passwords are only used when the users are created. Changing them in the file later does not update existing users.

The seed data also has 12 employees. Sara Ali and Omar Hassan have allowances and deductions that change over time,
Ali Reda is inactive, and Youssef Adel earns exactly the limit of the first tax bracket.

### Tests

They need no database or network.

```sh
dotnet test Backend/tests/Payroll.UnitTests
npm test --prefix Frontend -- --watch=false
```

## Architecture

The backend follows Clean Architecture. The outer layers depend on the inner ones, never the other way around.

| Project | Contains |
|---|---|
| `Payroll.Domain` | Entities and their rules, for example when an allowance applies |
| `Payroll.Application` | Use cases (one folder per command or query), validation, the payroll calculator, and interfaces for everything external |
| `Payroll.Dtos` | Response and settings classes |
| `Payroll.Infrastructure` | EF Core, repositories, JWT, seed data |
| `Payroll.Api` | Controllers, error handling, OData, startup |

**How a request is handled:** the controller sends a command to MediatR, a pipeline step validates it, and the handler
does the work through `IRepository<T>`. Controllers contain no business logic.

**Errors:** handlers throw exceptions such as `NotFoundException`. One `GlobalExceptionHandler` turns them into
Problem Details, so there are no try/catch blocks in the handlers.

| Code | Meaning |
|---|---|
| 400 | A field is invalid. The response lists the errors for each field |
| 401, 403 | Not logged in, not allowed |
| 404 | Not found |
| 409 | The email is already used |
| 422 | The request is valid, but there is no payslip for it, for example for an inactive employee |

**Frontend:** `pages` contains the screens, `services` the API calls, and `core` the login, token handling, route guards
and error messages. The UI checks simple rules for quick feedback and shows the API's own messages for the rest. The
guards only hide pages. The API checks every request.

### Main choices

- **Separate reads and writes.** Commands go through MediatR and validation. The employee list uses OData, which gives
  filtering, sorting and paging without writing a query for each case. The payslip is a MediatR query, because it has to
  be calculated.
- **The calculator is a plain class.** `PayrollCalculator` knows nothing about the database or HTTP, so its rules can be
  tested with simple numbers.
- **Money is `decimal` in C# and `numeric(18,2)` in PostgreSQL.** Both store decimal amounts exactly. A `double` cannot
  store values such as 0.10 exactly, so small errors would add up. The UI only displays amounts and never calculates.
- **Login uses short access tokens (15 minutes) and refresh tokens.** A refresh token works once. Using it again ends the
  session, because it may have been stolen.
- **Deleting is a soft delete.** The record stays in the database, and its email can be used again.

### Room to grow

- A new allowance or deduction is data, not code.
- New tax brackets, rates or caps are configuration.
- A new module, such as leave, gets its own entities, feature folder and controllers, and uses the same pipeline and
  error handling.

### Libraries

| Library | Reason |
|---|---|
| MediatR | One handler per use case, and one place to run validation. Version 12, because later versions need a commercial license |
| FluentValidation | Keeps the rules readable, testable and outside the controllers |
| EF Core and Npgsql | Data access and migrations for PostgreSQL |
| ASP.NET Core OData | Filtering, sorting and paging of the employee list |
| ASP.NET Core Identity and JwtBearer | Password hashing, lockout, roles and token checks, instead of writing security code by hand |
| Swashbuckle | Swagger page |
| xUnit, NSubstitute, EF Core InMemory, Vitest | Tests only |

The UI uses only Angular and RxJS, with no UI kit.

## Payroll rules

```
gross            = base salary + allowances of the month
income tax       = progressive brackets on the gross salary
social insurance = rate x base salary, up to the cap
net              = gross - income tax - social insurance - other deductions of the month
```

The rates are in the `Payroll` section of `Backend/src/Payroll.Api/appsettings.json`. The API does not start when the
brackets are out of order or a rate is not between 0 and 1.

**Example:** a base salary of 12,000 with allowances of 2,500 and the default rates (0% up to 5,000, 10% up to 10,000,
20% above, insurance 11% with a cap of 10,000):

| | |
|---|---|
| Gross | 14,500 |
| Income tax | 0 + 500 + 900 = 1,400 |
| Social insurance | 11% of 10,000 = 1,100 |
| **Net** | **12,000** |

**Rounding:** income tax and social insurance are each rounded once to 2 decimals, and half a cent is rounded up. Tax is
rounded after adding all brackets, not for each bracket. The net salary is calculated from the rounded amounts, so the
lines of a payslip always add up.

## Assumptions

- The tax and insurance numbers are examples, not the rules of a real country.
- Tax brackets are monthly. An income exactly on a limit belongs to the lower bracket.
- Allowances are taxed. Social insurance ignores them, and the cap limits the salary it is calculated on.
- Allowances and deductions apply to whole months, from a first month to an optional last month.
- The month of hiring is paid in full, even when the employee started later in the month.
- There is no payslip for an inactive employee, for a month before hiring, for a future month, or when the deductions are
  more than the gross salary.
- "Today" and "this month" are in UTC.

## Known limitations

- **No salary history.** Payslips are calculated on request from the current salary and status, so a raise also changes
  the payslips of past months.
- **The employee list has no total count.** The UI has Previous and Next, but cannot show "page 1 of 2". The API also
  returns every employee when `$top` is missing.
- **Invalid OData queries use OData's own error format**, with technical details, instead of Problem Details.
- **Get by ID does not return allowances and deductions**, even with `$expand`. The UI uses the list with a filter on the
  ID instead.
- **Two allowances with the same name and month are both paid.** Nothing checks for overlaps.
- **When two people edit the same employee, the last save wins.**
- **Users come only from the seed data.** There is no page to create them, and deleting an employee does not remove
  their login.
- **Tokens are kept in `sessionStorage`**, which a script injected into the page could read.
- **Domain uses the Identity package** for `ApplicationUser`, and **Application uses EF Core** for async queries. A stricter
  separation would hide both behind interfaces.

## With more time

1. Keep a history of salaries and store issued payslips.
2. Return Problem Details for OData errors, and add a total count and a default page size.
3. Add Docker images for the API and the UI, a CI pipeline and a health check endpoint.
4. Add API tests against a real PostgreSQL database.

## AI usage

This project was built with Claude Code, working step by step in one chat.

- **Written by AI:** most of the backend and frontend code, the tests and this README.
- **Decided or changed by me:** the requirements of each step, the architecture and OData approach (from an earlier project
  of mine), the use of Identity, the refresh tokens, the Docker Compose file, and corrections to the generated code.
- **Skill used:** `dotnet-clean-arch`, my own description of how I structure .NET projects, so the generated code follows
  the same structure.
