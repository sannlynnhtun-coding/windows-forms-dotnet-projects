---
name: micro-feature-vertical-slice
description: Architect, scaffold, and refactor C# and .NET solutions (Console, Web API, Web MVC, Minimal API, Blazor, Windows Forms) using micro-level feature-based vertical slice architecture, standardized Result<T> pattern, and EF Core Database First CLI scaffolding. Use when creating granular use-case feature folders (such as Features/CreateOrder or Features/CancelOrder), separating *.Database projects for EF Core Database First via dotnet ef dbcontext scaffold, implementing Result<T> with EnumRespType, separating micro-feature models and services without MediatR or Scrutor, or organizing any .NET app type around single-action vertical slices.
---

# Micro-Level Feature-Based Vertical Slice Architecture

> Historical source specification. Current repository work follows the global complete-workflow rules and [repository rules](../../rules.md), with ownership recorded in [workflow-ownership.json](../workflow-ownership.json). Preserve this document as the original migration reference; do not use its action-per-folder layout to split the current menu workflows.

Organize C# and .NET applications into granular, single-use-case feature folders (`Features/<UseCase>/`) rather than broad macro-level domain buckets (`Features/Orders/`) or horizontal technical layers (`Controllers/`, `Services/`, `Repositories/`).

## When to Use

- Scaffolding a new .NET solution across **Console App, Web API, Web MVC, Minimal API, Blazor, or Windows Forms** using micro-level feature folders
- Separating a dedicated **`*.Database`** project when using **EF Core Database First** exclusively via EF Core CLI commands (`dotnet ef dbcontext scaffold`)
- Implementing the standardized **`Result<T>`** and **`EnumRespType`** pattern across micro-feature services and host entry points
- Adding a new endpoint, MVC action, Blazor page, WinForms screen action, or console command as an isolated vertical slice
- Refactoring macro-level feature folders or N-layer services into self-contained micro-features
- Enforcing explicit Dependency Injection (`IServiceCollection`) without MediatR or Scrutor

## Core Architectural Principles

1. **Micro-Level Granularity (`1 Use Case = 1 Folder`)**: Create one folder per concrete action or menu item (e.g., `Features/CreateOrder/`, `Features/GetOrderDetails/`, `Features/CancelOrder/`). Never group unrelated operations into a broad domain folder.
2. **Dedicated `*.Database` Project for EF Core Database First**: Whenever EF Core is used, isolate `AppDbContext` and scaffolded entities inside a separate `<App>.Database` class library project. Use **EF Core Database First ONLY** via the `dotnet ef dbcontext scaffold` CLI command - never use Code First migrations (`dotnet ef migrations add`) or `OnConfiguring` hardcoded connection strings.
3. **Standardized `Result<T>` Pattern**: Every micro-feature service method must return `Result<TResponse>` using `EnumRespType` (`Success`, `Error`, `ValidationError`, `SystemError`, `NotFound`, `DuplicateRecord`, `InvalidData`, `BadRequest`) and boolean helpers (`IsSuccess`, `IsError`, `IsValidationError`, `IsSystemError`, `IsDataError`, `IsNotFound`, `IsDuplicateRecord`, `IsInvalidData`). Never throw exceptions for expected business or validation failures.
4. **Zero Shared Feature DTOs**: Keep request and response records dedicated to a single micro-feature (`CreateOrderRequest`, `CreateOrderResponse`). Never reuse request or response models across different slices even when properties overlap.
5. **Zero Cross-Feature Coupling**: Micro-feature services must not inject other micro-feature services. Place shared domain rules on entity methods, database transactions, or focused helpers in `Shared/`.
6. **Explicit Registration Over Reflection**: Do not use Scrutor, MediatR assembly scanning, or reflection-based endpoint discovery. Provide explicit `Add<Feature>Feature()` (and `Map<Feature>Endpoint()` for Minimal APIs) extension methods per slice and wire them in `Program.cs`.

## Standardized `Result<T>` Implementation (`Shared/Result.cs`)

Place `Result<T>` in `<App>.Shared` (or `<App>.Models/Shared/` in multi-project solutions) so both domain services and host UI/API layers share the exact contract:

```csharp
namespace Store.Shared;

public class Result<T>
{
    public bool IsSuccess { get; set; }
    public bool IsError => !IsSuccess;
    public bool IsValidationError => Type == EnumRespType.ValidationError;
    public bool IsSystemError => Type == EnumRespType.SystemError;
    public bool IsDataError => Type == EnumRespType.Error;
    public bool IsNotFound => Type == EnumRespType.NotFound;
    public bool IsDuplicateRecord => Type == EnumRespType.DuplicateRecord;
    public bool IsInvalidData => Type == EnumRespType.InvalidData;
    public bool IsBadRequest => Type == EnumRespType.BadRequest;

    private EnumRespType Type { get; set; }
    public T Data { get; set; } = default!;
    public string Message { get; set; } = string.Empty;

    public static Result<T> Success(T data, string message = "Success")
    {
        return new Result<T>
        {
            IsSuccess = true,
            Type = EnumRespType.Success,
            Data = data,
            Message = message
        };
    }

    public static Result<T> ValidationError(string message, T? data = default)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Type = EnumRespType.ValidationError,
            Data = data!,
            Message = message
        };
    }

    public static Result<T> SystemError(string message, T? data = default)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Type = EnumRespType.SystemError,
            Data = data!,
            Message = message
        };
    }

    public static Result<T> Error(string message = "Some Error Occured", T? data = default)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Type = EnumRespType.Error,
            Data = data!,
            Message = message
        };
    }

    public static Result<T> DuplicateRecordError(string message = "DuplicateRecord Error Occured", T? data = default)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Type = EnumRespType.DuplicateRecord,
            Data = data!,
            Message = message
        };
    }

    public static Result<T> NotFoundError(string message = "NotFound Error Occured", T? data = default)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Type = EnumRespType.NotFound,
            Data = data!,
            Message = message
        };
    }

    public static Result<T> InvalidDataError(string message = "InvalidData Error Occured", T? data = default)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Type = EnumRespType.InvalidData,
            Data = data!,
            Message = message
        };
    }

    public static Result<T> BadRequestError(string message = "User Input Error", T? data = default)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Type = EnumRespType.BadRequest,
            Data = data!,
            Message = message
        };
    }

    public enum EnumRespType
    {
        None = 0,
        Success = 1,
        Error = 2,
        ValidationError = 3,
        SystemError = 4,
        NotFound = 5,
        DuplicateRecord = 6,
        InvalidData = 7,
        BadRequest = 8
    }
}
```

### Mapping `Result<T>` in Host Entry Points

- **Minimal API / Web API**: Map `IsSuccess` -> `Results.Ok(result)` (or `Created`), `IsNotFound` -> `Results.NotFound(result)`, `IsValidationError` / `IsInvalidData` / `IsBadRequest` -> `Results.BadRequest(result)`, `IsDuplicateRecord` -> `Results.Conflict(result)`, `IsSystemError` -> `Results.StatusCode(500)`.
- **Blazor / Windows Forms / Console / Web MVC**: Branch directly on `result.IsSuccess`, `result.IsNotFound`, `result.IsValidationError`, and `result.IsInvalidData` to display `result.Message` or bind `result.Data`.

## EF Core Database First Rules (`*.Database` Project)

When using EF Core, always place the `DbContext` and generated entity models inside `<App>.Database`:

- **CLI-Only Scaffolding**: Generate and refresh models exclusively with `dotnet ef dbcontext scaffold`.
- **Mandatory `--no-onconfiguring`**: Always include `--no-onconfiguring` so connection strings remain externalized in configuration (`appsettings.json` / `Config/`) and injected via `DbContextOptions<AppDbContext>`.
- **Force Overwrite on Schema Updates**: Use `--force` when re-scaffolding updated database tables/views into `Entities/`.
- **No Code-First Migrations**: Do not create `Migrations/` folders or run `dotnet ef migrations` commands.

### Standard EF Core CLI Commands

```bash
# SQL Server Database First Scaffold
dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer   --project src/<App>.Database   --startup-project src/<App>.Api   --context AppDbContext   --context-dir .   --output-dir Entities   --no-onconfiguring   --force

# PostgreSQL (Npgsql) Database First Scaffold
dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection" Npgsql.EntityFrameworkCore.PostgreSQL   --project src/<App>.Database   --startup-project src/<App>.Api   --context AppDbContext   --context-dir .   --output-dir Entities   --no-onconfiguring   --force
```

*(For Console App or Windows Forms solutions without an API project, point `--startup-project` to `src/<App>.Console` or `src/<App>.WinForms`.)*

## Solution Structure Across All .NET App Types

Always keep `<App>.Database` as a separate project whenever EF Core is used, and organize features at the micro-level inside the host or domain project:

```text
src/
├── <App>.Database/                         # Separate EF Core Database First project (CLI scaffolded only)
│   ├── AppDbContext.cs
│   └── Entities/                           # Generated via dotnet ef dbcontext scaffold
│       ├── TblOrder.cs
│       └── TblOrderItem.cs
│
├── <App>.Models/                           # Optional shared contracts + Result<T> (when Blazor/WinForms calls API)
│   ├── Shared/
│   │   └── Result.cs
│   └── Features/
│       ├── CreateOrder/
│       │   └── CreateOrderModels.cs        # Namespace: <App>.Features.CreateOrder
│       └── GetCustomerById/
│           └── GetCustomerByIdModels.cs    # Namespace: <App>.Features.GetCustomerById
│
└── <App>.<Host>/                           # Console | WebApi | MinimalApi | WebMvc | Blazor | WinForms
    ├── Features/
    │   ├── CreateOrder/                    # Micro-Feature 1
    │   │   ├── CreateOrderModels.cs        # (If single-host without *.Models)
    │   │   ├── CreateOrderService.cs       # Core business logic + AppDbContext + Result<T>
    │   │   └── <HostEntryPoint>.cs         # See host mapping table below
    │   └── GetCustomerById/                # Micro-Feature 2
    │       ├── GetCustomerByIdModels.cs
    │       ├── GetCustomerByIdService.cs
    │       └── <HostEntryPoint>.cs
    ├── Shared/
    │   └── Result.cs                       # (If single-host without *.Models)
    └── Program.cs                          # Explicit DI registration (AddDbContext + Add<Feature>Feature)
```

### Host Entry Point Mapping by Application Type

Keep `<ActionName>Service.cs` identical across all host types; only the thin entry point file inside `Features/<ActionName>/` changes per .NET project type:

| .NET Application Type | Entry Point Inside `Features/<ActionName>/` | How It Invokes `<ActionName>Service` |
| :--- | :--- | :--- |
| **Minimal API** | `<ActionName>Endpoint.cs` | `app.MapPost(...)` / `app.MapGet(...)` injects `<ActionName>Service` |
| **Web API (Controllers)** | `<ActionName>Controller.cs` (or thin feature action) | `[HttpPost]` / `[HttpGet]` delegates directly to `<ActionName>Service` |
| **Web MVC** | `<ActionName>Controller.cs` + `<ActionName>.cshtml` | Controller action calls `<ActionName>Service` and returns `View(result)` |
| **Blazor (Server / WASM / SSR)** | `<ActionName>.razor` + `<ActionName>.razor.cs` | Injects `<ActionName>Service` (or typed `HttpClient` in WASM) |
| **Console App** | `<ActionName>Command.cs` | Resolves `<ActionName>Service` from `ServiceProvider` / CLI menu router |
| **Windows Forms** | `<ActionName>Form.cs` (or `UserControl`) | Form constructor injects `<ActionName>Service` via `IServiceProvider` |

## Step-by-Step Implementation Workflow

1. **Inspect Existing Solution Layout**: Check `.slnx`/`.sln`, `.csproj` references, `Program.cs`, `Shared/Result.cs`, and `appsettings.json` before creating files.
2. **Ensure `Result<T>` Exists**: Verify `Result<T>` with `EnumRespType` is present in `Shared/Result.cs` (or `<App>.Models/Shared/Result.cs`).
3. **Scaffold Database First (`*.Database`)**: If EF Core is used, ensure `<App>.Database` exists, references the EF Core provider + `Microsoft.EntityFrameworkCore.Design`, and run `dotnet ef dbcontext scaffold ... --no-onconfiguring --force`.
4. **Create the Micro-Feature Folder**: Add `Features/<ActionName>/` (and mirror under `*.Models/Features/<ActionName>/` when separating API contracts for Blazor/WinForms).
5. **Define Immutable Models (`<ActionName>Models.cs`)**: Use `sealed record` types for `<ActionName>Request` and `<ActionName>Response` in `<App>.Features.<ActionName>`.
6. **Implement the Slice Service (`<ActionName>Service.cs`)**:
   - Inject `AppDbContext` (from `<App>.Database`) and `ILogger` via C# primary constructor.
   - Propagate `CancellationToken` to all async I/O calls.
   - Use `AsNoTracking()` and `FirstOrDefaultAsync` for read queries; use explicit DB transactions for multi-table writes.
   - Return `Result<TResponse>.InvalidDataError(...)`, `ValidationError(...)`, `NotFoundError(...)`, `DuplicateRecordError(...)`, `SystemError(...)`, or `Success(data, message)`.
7. **Add the Thin Host Entry Point**: Create the Minimal API endpoint, MVC/API controller, Blazor component, WinForms form/control, or Console command inside `Features/<ActionName>/` and inspect `result.IsSuccess` / `result.IsNotFound` / `result.IsInvalidData`.
8. **Register Explicitly in `Program.cs`**: Register `builder.Services.AddDbContext<AppDbContext>(...)` and `builder.Services.Add<ActionName>Feature()` without Scrutor or reflection.

## Code Template (`*.Database` + Micro-Feature Slice with `Result<T>`)

### 1. Micro-Feature Models, Service & Registration (`Features/GetCustomerById/`)

```csharp
using Microsoft.EntityFrameworkCore;
using Store.Database;
using Store.Shared;

namespace Store.Features.GetCustomerById;

public sealed record GetCustomerByIdRequest(int CustomerId);

public sealed record GetCustomerByIdResponse(int CustomerId, string Name);

public sealed class GetCustomerByIdService(AppDbContext db)
{
    public async Task<Result<GetCustomerByIdResponse>> ExecuteAsync(
        GetCustomerByIdRequest request,
        CancellationToken ct = default)
    {
        if (request.CustomerId <= 0)
        {
            return Result<GetCustomerByIdResponse>.InvalidDataError("Customer ID must be greater than zero.");
        }

        var customer = await db.TblCustomers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == request.CustomerId, ct);

        if (customer is null)
        {
            return Result<GetCustomerByIdResponse>.NotFoundError($"Customer with ID {request.CustomerId} not found.");
        }

        var response = new GetCustomerByIdResponse(customer.CustomerId, customer.Name);
        return Result<GetCustomerByIdResponse>.Success(response, "Customer found successfully.");
    }
}

public static class GetCustomerByIdRegistration
{
    public static IServiceCollection AddGetCustomerByIdFeature(this IServiceCollection services)
    {
        services.AddScoped<GetCustomerByIdService>();
        return services;
    }
}
```

### 2. Host Wiring Examples (`Program.cs` & Entry Points)

```csharp
// Program.cs (Console, Web API, Web MVC, Minimal API, Blazor, Windows Forms)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddGetCustomerByIdFeature();
```

```csharp
// Minimal API Entry Point (Features/GetCustomerById/GetCustomerByIdEndpoint.cs)
public static class GetCustomerByIdEndpoint
{
    public static IEndpointRouteBuilder MapGetCustomerByIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/customers/{id:int}", async (
            int id,
            GetCustomerByIdService service,
            CancellationToken ct) =>
        {
            var result = await service.ExecuteAsync(new GetCustomerByIdRequest(id), ct);

            if (result.IsSuccess) return Results.Ok(result);
            if (result.IsNotFound) return Results.NotFound(result);
            if (result.IsInvalidData || result.IsValidationError) return Results.BadRequest(result);

            return Results.StatusCode(500);
        });

        return app;
    }
}
```

```csharp
// Console App Entry Point (Features/GetCustomerById/GetCustomerByIdCommand.cs)
public sealed class GetCustomerByIdCommand(GetCustomerByIdService service)
{
    public async Task RunAsync(int id, CancellationToken ct = default)
    {
        Result<GetCustomerByIdResponse> result = await service.ExecuteAsync(new GetCustomerByIdRequest(id), ct);

        if (result.IsSuccess)
        {
            Console.WriteLine($"Message: {result.Message}");
            Console.WriteLine($"Customer Name: {result.Data.Name}");
            return;
        }

        if (result.IsNotFound)
        {
            Console.WriteLine($"Not Found: {result.Message}");
            return;
        }

        if (result.IsInvalidData || result.IsValidationError)
        {
            Console.WriteLine($"Validation Error: {result.Message}");
            return;
        }

        Console.WriteLine($"Error: {result.Message}");
    }
}
```

## Gotchas

- **Use `result.Data`, not `result.Value`**: Always access the payload through `result.Data` and check status via `result.IsSuccess`, `result.IsError`, `result.IsNotFound`, `result.IsInvalidData`, `result.IsValidationError`, `result.IsDuplicateRecord`, and `result.IsSystemError`.
- **Never put EF Core entities inside `Features/`**: Keep all scaffolded entities and `AppDbContext` isolated inside `<App>.Database` so re-running `dotnet ef dbcontext scaffold --force` never overwrites feature code.
- **Never use Code First migrations**: Always modify the database schema first and re-run `dotnet ef dbcontext scaffold` with `--no-onconfiguring --force`.
- **Do not create "God Feature" folders**: Keep each folder scoped to a single action/use case across all host types.
- **Do not add pass-through repositories or Scrutor**: Inject `AppDbContext` directly into `<ActionName>Service` and register every slice explicitly in `Program.cs`.
