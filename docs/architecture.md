# e-state Backend Architecture

**Backend repository:** `e-state-api`  
**Frontend repository:** `e-state-web`

## 1. Purpose

e-state is an Irish property sales platform that combines property listings with a lightweight transaction workspace. The backend will support real buyers, sellers, and professionals, so important workflows, permissions, audit history, and document access must be enforced by the backend.

This document describes the intended architecture and boundaries. Follow established boundaries when adding functionality. Introduce components and infrastructure, implement planned features, or restructure existing code only when the current task requires it.

### Applying this guide

- Treat dependency boundaries, authorization, business invariants, and consistency requirements as architectural constraints.
- Treat naming conventions, folder layouts, and code examples as guidance. Examples illustrate responsibilities and are not mandatory class structures or complete implementations.
- Follow existing implementation patterns where they respect these boundaries. Prefer the simplest implementation that satisfies the current use case.
- Do not add a handler, service, repository, validator, mapper, or interface merely because an example contains one.
- If existing code conflicts with a required boundary, identify the discrepancy and address it within the scope of the task. Avoid unrelated refactoring.

## 2. Architecture summary

The backend will be:

> An explicit vertical-slice modular monolith with pragmatic Clean Architecture boundaries, a behavioral domain model, and lightweight CQRS.

In practical terms:

| Concern | Decision |
| --- | --- |
| Deployment | One ASP.NET Core modular monolith |
| Database | One PostgreSQL database |
| Code boundaries | `Api`, `Application`, `Domain`, and `Infrastructure` projects |
| Organization | Business modules; grouped Minimal API routes; application vertical slices |
| Writes | Explicit application operations, domain behavior, repositories, and one transaction |
| Reads | Direct EF Core, Dapper, or SQL projections into response models |
| Request handling | ASP.NET Core Minimal APIs grouped by resource or business module; explicit calls to application operations |
| Background work | PostgreSQL outbox processed by `BackgroundService` |
| Files | Private S3-compatible object storage |
| API | REST using Minimal APIs and OpenAPI; no URL version prefix initially |

The architecture deliberately avoids:

- microservices;
- event sourcing;
- separate read and write databases;
- generic repositories;
- MediatR or MinimalCQRS as a required dispatch layer;
- internal event chains for workflows that require immediate consistency;
- a class, interface, or abstraction solely to satisfy an architecture diagram.

## 3. System boundary

The frontend and backend live in separate repositories and communicate only through REST/OpenAPI.

```mermaid
flowchart LR
    Browser["Browser"] --> Web["Next.js web application"]
    Web -->|"REST / OpenAPI"| Api["ASP.NET Core API"]
    Api --> Database[("PostgreSQL")]
    Api --> Storage["Private object storage"]
    Database --> Outbox["Outbox messages"]
    Outbox --> Worker["BackgroundService"]
    Worker --> Providers["Email and notification providers"]
```

The backend owns:

- authentication integration and authorization;
- database schema and migrations;
- business rules and workflow state;
- offer history and audit records;
- document metadata, storage keys, and access checks;
- required-document matching;
- activity records, notifications, and action items;
- background jobs and outbox processing.

The frontend owns:

- UI and presentation;
- Next.js routing;
- forms and client-side interaction;
- frontend-facing models;
- API adapters and generated OpenAPI transport types.

The frontend must not reproduce backend permission, document-matching, or workflow rules.

## 4. Repository and solution structure

The backend repository should begin with the following structure:

```text
e-state-api/
  EState.sln

  src/
    EState.Api/
      Program.cs
      Auth/
      Shared/
        Endpoints/
          ApiEndpointGroup.cs
      Modules/

    EState.Application/
      Abstractions/
      Modules/

    EState.Domain/
      Modules/

    EState.Infrastructure/
      Auth/
      Persistence/
      Storage/
      Outbox/
      Notifications/

  tests/
    EState.Domain.Tests/
    EState.IntegrationTests/

  db/
    seeds/
    dev/

  docker-compose.yml
```

Each `.csproj` is a separate .NET build unit and produces its own assembly. Publishing `EState.Api` includes its referenced assemblies, so the result remains one deployable application rather than several services.

### Project references

```mermaid
flowchart BT
    Domain["EState.Domain"]
    Application["EState.Application"] --> Domain
    Infrastructure["EState.Infrastructure"] --> Application
    Infrastructure --> Domain
    Api["EState.Api"] --> Application
    Api --> Infrastructure
```

The dependency rules are:

- `Domain` references no other e-state project and does not depend on HTTP, persistence, object storage, or external provider packages.
- `Application` references `Domain`.
- `Infrastructure` references `Application` and `Domain` to implement their abstractions.
- `Api` references `Application` and `Infrastructure` and acts as the composition root.

Project references enforce dependency direction between e-state projects. Keep infrastructure packages out of Domain and Application as well; project references alone cannot prevent an inappropriate direct package dependency. Api references Infrastructure for composition, but HTTP operations should depend on application contracts rather than access the database directly.

## 5. Business modules

Initial modules will likely include:

```text
Identity
Users
Properties
Listings
Offers
Sales
Documents
Tasks
Notifications
Activity
Audit
```

Modules are initially organizational boundaries, not separate services or databases. Important application workflows may coordinate several modules directly when they must complete in one transaction.

For example, `AcceptOffer` may use domain objects and repositories owned by Offers, Listings, and Sales. Interfaces or asynchronous events should not be introduced merely to disguise that real business dependency.

## 6. Vertical slices

A vertical slice represents one complete user action or query. Colocate application logic, inputs, results, and any use-case-specific validation. Shared domain and infrastructure components remain in their owning projects.

Keep application operations organized by use case. At the API boundary, group related routes by individual resource or collection responsibility.

One possible layout uses a handler for a write and an application read operation for a simple query. Include the types that carry a meaningful responsibility in each slice.

```text
EState.Application/
  Modules/
    Listings/
      CreateListing/
        CreateListingCommand.cs
        CreateListingHandler.cs
        CreateListingResult.cs

      GetListing/
        GetListingResult.cs
        IListingReader.cs
```

The API module can contain both endpoint groups when it has individual and collection operations:

```text
EState.Api/
  Shared/
    Endpoints/
      ApiEndpointGroup.cs
  Modules/
    Listings/
      Endpoints/
        ListingEndpoints.cs
        ListingsEndpoints.cs
      CreateListingRequest.cs
```

Keep transport models in Api and add separate response models or mappers when the HTTP contract differs from the application result.

Shared objects do not belong to an individual slice:

```text
EState.Domain/Modules/Listings/Listing.cs
EState.Infrastructure/Persistence/Listings/ListingReader.cs
EState.Infrastructure/Persistence/Listings/ListingConfiguration.cs
```

Keep feature-specific EF Core configurations alongside the feature's persistence code. Put configurations shared across features, such as timestamp mappings, in `Persistence/Configurations/`.

## 7. Pragmatic domain-driven design

Domain-driven design is used where e-state has meaningful business behavior. Entities expose business operations instead of allowing arbitrary property mutation.

Prefer:

```csharp
offer.Accept();
listing.MarkSaleAgreed(offer.Id);
```

Avoid:

```csharp
offer.Status = OfferStatus.Accepted;
listing.Status = ListingStatus.SaleAgreed;
```

An entity protects its own invariants:

```csharp
public sealed class Offer
{
    public OfferStatus Status { get; private set; }

    public void Accept()
    {
        if (Status != OfferStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending offers can be accepted."
            );
        }

        Status = OfferStatus.Accepted;
    }
}
```

Pragmatic DDD does not require value objects, domain services, interfaces, or domain events for every piece of data. Rich behavior is most valuable for offers, listings, sales, verification, permissions, documents, and tasks. Simple read records may remain simple.

## 8. Lightweight CQRS

Commands change state:

```text
CreateListing
SubmitOffer
AcceptOffer
UploadDocument
CompleteTask
```

Queries read state:

```text
GetListing
GetOfferHistory
GetSaleDocuments
GetUserTasks
```

Both use the same application and PostgreSQL database. No command bus, mediator, separate read database, or projection service is required.

Writes normally load domain entities and call business methods. Reads can project directly into the shape required by an API response.

## 9. Explicit request handling

Use ASP.NET Core Minimal APIs for all HTTP endpoints. Group related routes under a common prefix.

An endpoint is an individual HTTP operation (for example, `POST /api/listing`). An `Endpoints` class is an ordinary C# class that groups related operations and serves the same architectural role as a traditional controller.

### Endpoint groups

Use a singular resource name for a class that groups individual operations, such as `ListingEndpoints`. Use a plural resource name for a class that groups collection operations, such as `ListingsEndpoints`. Introduce each class when its routes are needed. See [resource paths](#resource-paths) for the corresponding URL convention.

Use the shared endpoint-group base class to map a resource or module's routes. `ApiEndpointGroup` is the preferred name for this abstraction; the existing `ApiEndpoint` name represents the same role. The existing `GroupName` property has the same purpose as the proposed `RoutePrefix`. Do not rename either solely as part of unrelated work.

```csharp
namespace EState.Api.Shared.Endpoints;

public abstract class ApiEndpointGroup
{
    protected abstract string RoutePrefix { get; }

    public void MapEndpoints(IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup($"/api/{RoutePrefix}");
        MapRoutes(group);
    }

    protected abstract void MapRoutes(RouteGroupBuilder group);
}
```

`RoutePrefix` is relative to `/api`. Use `listing` in `ListingEndpoints` and `listings` in `ListingsEndpoints`. Register groups during application startup using the project's established registration mechanism. Sections 10 and 11 show the create and get operations together in `ListingEndpoints`.

### Responsibilities

Keep the HTTP boundary thin. Endpoint groups register routes and declare HTTP metadata. Route methods receive bound and validated requests, delegate to application operations, and translate results into HTTP responses. Authentication and coarse-grained access requirements belong at this boundary; resource-specific authorization belongs in the application operation or read contract.

Use a handler when it provides a meaningful boundary for business logic, validation, or coordination. For a simple read, call an application read contract directly. A handler can coordinate an entire use case and call domain objects and repositories without an intermediate service.

```text
Write: HTTP → ListingEndpoints.CreateListing → CreateListingHandler
       → domain behavior / repositories → unit of work

Read:  HTTP → ListingEndpoints.GetListing → IListingReader
       → database projection
```

Avoid generic dispatchers, per-operation endpoint classes created only for symmetry, and forwarding layers that provide no meaningful responsibility or boundary.

## 10. Create listing example

### Domain entity

```csharp
namespace EState.Domain.Modules.Listings;

public enum ListingStatus
{
    Draft,
    Published,
    SaleAgreed,
    Archived
}

public sealed class Listing
{
    private Listing()
    {
    }

    private Listing(
        Guid id,
        Guid sellerId,
        string title,
        string address,
        int? askingPriceEur,
        DateTimeOffset createdAtUtc)
    {
        Id = id;
        SellerId = sellerId;
        Title = title;
        Address = address;
        AskingPriceEur = askingPriceEur;
        Status = ListingStatus.Draft;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid SellerId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public int? AskingPriceEur { get; private set; }
    public ListingStatus Status { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public static Listing Create(
        Guid sellerId,
        string title,
        string address,
        int? askingPriceEur,
        DateTimeOffset createdAtUtc)
    {
        if (sellerId == Guid.Empty)
        {
            throw new ArgumentException(
                "A listing must have a seller.",
                nameof(sellerId)
            );
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "A listing must have a title.",
                nameof(title)
            );
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ArgumentException(
                "A listing must have an address.",
                nameof(address)
            );
        }

        if (askingPriceEur < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(askingPriceEur),
                "The asking price cannot be negative."
            );
        }

        return new Listing(
            Guid.NewGuid(),
            sellerId,
            title.Trim(),
            address.Trim(),
            askingPriceEur,
            createdAtUtc
        );
    }

    public void Publish()
    {
        if (Status != ListingStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft listings can be published."
            );
        }

        Status = ListingStatus.Published;
    }

    public void MarkSaleAgreed(Guid acceptedOfferId)
    {
        if (acceptedOfferId == Guid.Empty)
        {
            throw new ArgumentException(
                "An accepted offer is required.",
                nameof(acceptedOfferId)
            );
        }

        if (Status != ListingStatus.Published)
        {
            throw new InvalidOperationException(
                "Only published listings can become sale agreed."
            );
        }

        Status = ListingStatus.SaleAgreed;
    }
}
```

### Application abstractions

```csharp
public interface ICurrentUser
{
    Guid UserId { get; }
}

public interface IListingRepository
{
    Task Add(
        Listing listing,
        CancellationToken cancellationToken
    );
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken
    );
}
```

The seller ID comes from the authenticated backend user rather than a `seller_id` supplied by the frontend.

### Command and result

```csharp
public sealed record CreateListingCommand(
    string Title,
    string Address,
    int? AskingPriceEur
);

public sealed record CreateListingResult(Guid ListingId);
```

The command expresses the application operation independently of HTTP. Simple field-level validation belongs on the API request model. Use application validation for rules specific to a use case that do not naturally belong to a domain object. Add a dedicated validator only when that validation has a meaningful responsibility.

The domain repeats essential invariant checks so invalid entities cannot be created through another entry point. Database constraints protect persistence and cross-request consistency.

### Command handler

```csharp
public sealed class CreateListingHandler(
    ICurrentUser currentUser,
    IListingRepository listingRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
{
    public async Task<CreateListingResult> Handle(
        CreateListingCommand command,
        CancellationToken cancellationToken)
    {
        var listing = Listing.Create(
            sellerId: currentUser.UserId,
            title: command.Title,
            address: command.Address,
            askingPriceEur: command.AskingPriceEur,
            createdAtUtc: timeProvider.GetUtcNow()
        );

        await listingRepository.Add(
            listing,
            cancellationToken
        );

        await unitOfWork.SaveChangesAsync(
            cancellationToken
        );

        return new CreateListingResult(listing.Id);
    }
}
```

### API request model

```csharp
using System.ComponentModel.DataAnnotations;

public sealed class CreateListingRequest
{
    [Required, StringLength(200)]
    public required string Title { get; init; }

    [Required, StringLength(500)]
    public required string Address { get; init; }

    [Range(0, int.MaxValue)]
    public int? AskingPriceEur { get; init; }
}
```

Ensure request validation is enabled in the API's configured validation pipeline. The example uses request-model annotations rather than a separate validator for the same field rules. `Listing.Create` still protects its invariants.

The `CreateListing` HTTP method is part of `ListingEndpoints`, shown with the read operation in section 11.

Runtime flow:

```text
POST /api/listing
→ request binding and validation
→ ListingEndpoints.CreateListing()
→ CreateListingCommand
→ CreateListingHandler.Handle()
→ Listing.Create()
→ ListingRepository.Add()
→ UnitOfWork.SaveChangesAsync()
→ 201 Created
```

## 11. Get listing example

In this example, the endpoint calls the application read contract directly. Infrastructure owns the database projection. To illustrate resource-level authorization, this example assumes a seller-facing lookup that returns only listings owned by the authenticated caller. This is not a product decision about public listing visibility; public and participant-facing queries must use their actual access rules.

### Result

```csharp
public sealed record GetListingResult(
    Guid Id,
    string Title,
    string Address,
    int? AskingPriceEur,
    ListingStatus Status,
    DateTimeOffset CreatedAtUtc
);
```

### Application read contract

```csharp
public interface IListingReader
{
    Task<GetListingResult?> Get(
        Guid listingId,
        CancellationToken cancellationToken
    );
}
```

### Direct read projection

```csharp
public sealed class ListingReader(
    EStateDbContext database,
    ICurrentUser currentUser)
    : IListingReader
{
    public Task<GetListingResult?> Get(
        Guid listingId,
        CancellationToken cancellationToken)
    {
        return database.Listings
            .AsNoTracking()
            .Where(listing => listing.Id == listingId
                && listing.SellerId == currentUser.UserId)
            .Select(listing => new GetListingResult(
                listing.Id,
                listing.Title,
                listing.Address,
                listing.AskingPriceEur,
                listing.Status,
                listing.CreatedAtUtc
            ))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
```

This query asks PostgreSQL for the columns required by the response and applies the example's access restriction in the query. It does not construct a tracked domain entity because no state is being changed. A simple read does not need a handler merely to forward to the reader.

### Listing endpoints

Group the create and get HTTP operations in the same API class:

```csharp
public sealed class ListingEndpoints : ApiEndpointGroup
{
    protected override string RoutePrefix => "listing";

    protected override void MapRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}", GetListing)
            .RequireAuthorization()
            .Produces<GetListingResult>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("", CreateListing)
            .RequireAuthorization()
            .Produces<CreateListingResult>(StatusCodes.Status201Created)
            .ProducesValidationProblem();
    }

    private static async Task<IResult> CreateListing(
        CreateListingRequest request,
        CreateListingHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new CreateListingCommand(
            request.Title,
            request.Address,
            request.AskingPriceEur
        );

        var result = await handler.Handle(
            command,
            cancellationToken
        );

        return Results.Created(
            $"/api/listing/{result.ListingId}",
            result
        );
    }

    private static async Task<IResult> GetListing(
        Guid id,
        IListingReader listingReader,
        CancellationToken cancellationToken)
    {
        var result = await listingReader.Get(
            id,
            cancellationToken
        );

        return result is null
            ? Results.NotFound()
            : Results.Ok(result);
    }
}
```

Both routes require authentication in this seller-facing example. Use the actual authorization policy and transport models of the feature being implemented; a public listing endpoint may allow anonymous access but must still enforce its public visibility rules. Use the application result directly as the HTTP response only when its shape matches the intended transport contract.

Register the endpoint group at startup, for example:

```csharp
new ListingEndpoints().MapEndpoints(app);
```

This illustrates explicit registration for a stateless group, not a requirement to replace an established group-registration mechanism. Register the application dependencies with DI before building the app. The examples omit unrelated startup configuration.

Runtime flow:

```text
GET /api/listing/{id}
→ ListingEndpoints.GetListing()
→ IListingReader (implemented by ListingReader)
→ authorized PostgreSQL projection
→ GetListingResult
→ 200 OK or 404 Not Found
```

## 12. EF Core mapping and migrations

Domain entities should not contain EF Core attributes. Infrastructure defines their PostgreSQL mapping:

```csharp
public sealed class ListingConfiguration
    : IEntityTypeConfiguration<Listing>
{
    public void Configure(
        EntityTypeBuilder<Listing> builder)
    {
        builder.ToTable("listings");

        builder.HasKey(listing => listing.Id);

        builder.Property(listing => listing.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(listing => listing.Address)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(listing => listing.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(listing => listing.SellerId);
        builder.HasIndex(listing => listing.Status);
    }
}
```

During early development, database rows are disposable. Use `make db-reset` (`scripts/db-reset.sh`) to recreate the disposable local schema from the current EF model; no migrations are tracked during this phase. Never use a destructive reset against a shared environment or data that must be preserved.

Once data must be preserved, introduce an initial migration against a fresh database. The schema workflow then becomes:

```text
Change domain entity or EF configuration
→ generate an EF migration
→ inspect the generated migration and SQL
→ apply it deliberately
```

Use generated EF migrations for ordinary schema changes. Use handwritten SQL inside migrations for PostgreSQL-specific constraints, partial indexes, data migrations, or features EF cannot express clearly.

## 13. Tasks and asynchronous code

`Task` represents work that completes later. `Task<T>` completes later and produces a value.

```csharp
Task SaveChangesAsync();
Task<Listing?> GetListingAsync();
```

`await` allows ASP.NET to handle other requests while waiting for database or network I/O:

```csharp
var listing = await listingRepository.Get(
    listingId,
    cancellationToken
);
```

A `Task` is not necessarily a new thread and is not a durable background job. Durable background work belongs in the outbox and worker.

## 14. Repositories and unit of work

Repositories encapsulate meaningful aggregate persistence operations:

```csharp
var offer = await offerRepository.GetPendingOffer(
    offerId,
    cancellationToken
);
```

An EF Core implementation normally uses LINQ, which EF converts to SQL. Dapper or handwritten SQL may be used for complex queries.

Avoid generic repositories such as `IRepository<TEntity>`. Prefer business-specific contracts such as:

```text
IOfferRepository
IListingRepository
ISaleRepository
```

EF Core's `DbContext` already behaves as a unit of work. It can implement the application interface directly:

```csharp
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken
    );
}

public sealed class EStateDbContext(
    DbContextOptions<EStateDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Listing> Listings => Set<Listing>();
}
```

All repositories participating in one request share the same scoped `EStateDbContext`. The application operation calls `SaveChangesAsync` once to make the transaction boundary explicit.

Do not let each repository commit independently during an important multi-record workflow. Repositories stage changes; the application operation owns the commit.

A single EF Core commit makes its tracked database changes atomic; it does not by itself protect decisions made from earlier reads against concurrent requests. Use appropriate database constraints, optimistic concurrency, locking, or transaction isolation for important invariants. Direct SQL or Dapper writes that must be atomic with EF changes must enlist in the same database transaction. External systems are not part of that transaction.

## 15. Dependency injection

Application and infrastructure instance classes declare their dependencies through constructors. Minimal API methods may receive registered dependencies as method parameters:

```csharp
public sealed class CreateListingHandler(
    ICurrentUser currentUser,
    IListingRepository listingRepository,
    IUnitOfWork unitOfWork)
{
}
```

Infrastructure registers implementations with ASP.NET's service container:

```csharp
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<EStateDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("PostgreSql")
            );
        });

        services.AddScoped<
            IListingRepository,
            ListingRepository
        >();

        services.AddScoped<IListingReader, ListingReader>();

        services.AddScoped<IUnitOfWork>(services =>
            services.GetRequiredService<EStateDbContext>()
        );

        return services;
    }
}
```

`DependencyInjection.cs` is a conventional filename, not a special .NET filename. `ServiceRegistration.cs` or `InfrastructureServices.cs` would also work.

Common lifetimes are:

```text
Transient  new instance whenever requested
Scoped     one instance per DI scope (normally one HTTP request)
Singleton  one instance for the application lifetime
```

EF Core contexts and repositories should normally be scoped. Register application handlers and shared dependencies such as `TimeProvider` and the `ICurrentUser` implementation as needed. Resolve scoped dependencies inside a scope for background work; do not capture them in a singleton or a route-registration object.

### Logging

Use the built-in .NET `ILogger<T>` directly with the built-in logging providers. Prefer constructor injection when an instance class or application handler logs across multiple methods. Minimal API route methods can request a logger through a method parameter when needed. Keep diagnostic logging out of the Domain layer.

- Use constant message templates and pass property values as separate arguments, as in `logger.LogInformation("Listing {ListingId} created", listing.Id)`. String interpolation turns those properties into plain text before the logger receives them.
- Use `BeginScope()` when multiple logs in one operation share context such as `ListingId`. Dispose the scope with `using` at the end of the operation. The console includes scopes through `Logging:Console:IncludeScopes` in `appsettings.json`.
- Use `Information` for meaningful business operations and `Debug` for diagnostic detail. Avoid repetitive endpoint-hit logs and keep sensitive data out of log messages and scopes.

## 16. Important cross-module workflows

Keep workflows that require immediate consistency explicit in one application operation. A handler can coordinate the participating modules, as in this example.

```csharp
public async Task<AcceptOfferResult> Handle(
    AcceptOfferCommand command,
    CancellationToken cancellationToken)
{
    var offer = await offerRepository.GetPendingOffer(
        command.OfferId,
        cancellationToken
    );

    var listing = await listingRepository.Get(
        offer.ListingId,
        cancellationToken
    );

    listing.EnsureOwnedBy(currentUser.UserId);

    offer.Accept();
    listing.MarkSaleAgreed(offer.Id);

    var sale = Sale.CreateFrom(listing, offer);

    await saleRepository.Add(sale, cancellationToken);
    await activityRepository.Add(
        Activity.OfferAccepted(sale.Id, offer.Id),
        cancellationToken
    );
    await outbox.Add(
        new OfferAcceptedNotification(sale.Id),
        cancellationToken
    );

    await unitOfWork.SaveChangesAsync(cancellationToken);

    return new AcceptOfferResult(sale.Id);
}
```

The example omits explicit not-found handling, audit and task creation, and concurrency configuration for readability. These are not optional where the actual workflow requires them. The following happen in one transaction:

- accept the offer;
- mark the listing sale agreed;
- create the sale and participants;
- create required activity and audit records;
- create tasks when they are part of the immediate workflow;
- write outbox messages.

Email and other asynchronous delivery happen later through the worker. Protect against competing offer acceptances with database-enforced uniqueness (for example, one sale per listing if that is the business invariant) and appropriate concurrency control. Map expected conflicts consistently at the API boundary.

## 17. Outbox and background work

The transaction writes an outbox row alongside business state:

```text
outbox_messages
- id
- type
- payload_json
- occurred_at_utc
- processed_at_utc
- attempt_count
- last_error
```

A `BackgroundService` polls and processes these messages with idempotency, retries, and failure logging. Assume delivery may be attempted more than once. Where supported, use a stable idempotency key for external delivery; coordinate message claims when multiple workers can run concurrently. Create a DI scope for each processing batch or message as appropriate, and propagate cancellation.

Initially, the worker may run inside `EState.Api`. A separate `EState.Worker` executable should be added only if scaling or deployment requirements justify it.

## 18. Documents

The document model separates physical files, business meaning, and contextual associations:

```text
FileRecord
→ Document
→ property_document_links / sale_document_links / user_document_links
```

Explicit association tables are preferred over a polymorphic `context_type` and `context_id` link because PostgreSQL can enforce real foreign keys.

Required documents are checklist expectations rather than uploaded files:

```text
required_sale_documents
- id
- sale_id
- type
- title
- owner_role
- created_at_utc
```

The backend merges required and uploaded documents into a frontend-facing response:

```csharp
public sealed record SaleDocumentRow(
    string Title,
    string OwnerLabel,
    string Status,
    string? FileUrl,
    DateTimeOffset? LastUpdatedAt
);
```

Object storage remains private. An authorized API endpoint either streams a file or issues a short-lived signed URL after checking sale participation and document permissions.

## 19. Activity, audit, notifications, and tasks

These concepts remain separate:

- **Activity:** product-facing history visible to participants.
- **Audit:** internal security and compliance record.
- **Notification:** passive information delivered in-app or externally.
- **Task:** an action a user is expected to complete.

One action may create records in several of these systems, but they should not be collapsed into one generic table.

## 20. API conventions

Start without a URL version prefix. Add formal API versioning when independently released clients cannot be upgraded with the backend.

Use:

- OpenAPI as the authoritative transport contract;
- standard `ProblemDetails` error responses;
- UTC timestamps;
- snake-case JSON if retaining the frontend's current naming convention;
- explicit action endpoints for business workflows;
- authorization on every protected endpoint;
- optimistic concurrency and database constraints for important workflows.

### Resource paths

- Use singular resource names for individual entity operations, including creation, retrieval, modification, and lifecycle actions. E.g., `GET /api/listing/{id}`, `POST /api/listing`.
- Use plural resource names for collection operations, including searching, filtering, aggregation, and bulk operations. E.g., `GET /api/listings`, `GET /api/listings/?county=dublin&bedrooms=3`.
- Apply the same convention to nested resources. E.g., `/api/listing/{id}/offers` for multiple offers and `/api/listing/{id}/offer/{offerId}` for an individual offer.
- Separate individual and collection operations into endpoint classes where appropriate, such as `ListingEndpoints` and `ListingsEndpoints`, to maintain clear responsibilities as the API grows.

### Validation

Declare required client inputs with non-nullable `required` properties and ensure the request validation or serializer configuration rejects explicit nulls where null is not permitted. JSON property presence and nullability are separate checks (see [System.Text.Json nullable annotations](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/nullable-annotations)). Keep server-assigned fields out of request models.

Use data annotations on request models for field-level rules. Ensure Minimal API validation is registered and active for the project's target framework (for example, `AddValidation()` on .NET 10 when using its [built-in validation](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/validation?view=aspnetcore-10.0)). Use application validation for use-case-specific rules and domain methods for invariants. Do not create a dedicated validator merely to duplicate request-model validation. Preserve the API's `400 Bad Request` validation contract, including errors keyed by C# property paths such as `Property.Address.Line1`.

Listing requests and responses use lowercase snake case for enum values such as `semi_detached` and `b2`. OpenAPI lists the accepted enum values. Asking price in euros and floor area in square metres are optional, non-negative 32-bit integers. Both fields accept null.

### Authorization

Enforce authentication and general access policies at the HTTP boundary. Application operations or their read contracts must enforce resource-specific authorization, including ownership, participation, and document access. Apply these restrictions to direct read projections as well as writes. Domain entities enforce business invariants independently of HTTP.

Derive the caller's identity from trusted authentication context rather than request input. Development-only identities must not bypass authentication or authorization outside explicitly controlled local development.

### Error handling

Use a consistent mapping of expected application failures to HTTP `ProblemDetails` responses at the API boundary. Distinguish invalid input, unauthorized or forbidden access, missing resources, and state or concurrency conflicts. Follow the established error-handling mechanism; do not introduce a new exception hierarchy or result abstraction solely for consistency with an example.

The domain examples use ordinary exceptions to illustrate invariant checks. Do not assume every `InvalidOperationException` or `ArgumentException` represents a client error. Map explicitly recognized business failures and treat unexpected failures as internal errors. Do not expose internal exception details to clients.

The frontend may generate transport types from OpenAPI, but feature API adapters should map them into frontend-facing models where appropriate.

## 21. Testing strategy

Follow the project's selective, risk-based [testing standards](testing-standards.md). The following examples illustrate meaningful risks to consider when deciding whether a test is useful.

Small unit tests can protect meaningful domain behavior, such as preventing acceptance of a withdrawn offer.

```csharp
[Fact]
public void CannotAcceptWithdrawnOffer()
{
    var offer = Offer.CreatePending(/* ... */);
    offer.Withdraw();

    Assert.Throws<InvalidOperationException>(
        () => offer.Accept()
    );
}
```

Integration tests against disposable PostgreSQL are appropriate when correctness depends on database semantics, such as mappings, constraints, transactions, or concurrency.

An integration test for competing accepted offers should:

1. Create a seller, listing, and two pending offers.
2. send two accept requests concurrently;
3. verify only one succeeds;
4. verify exactly one sale exists;
5. verify the listing is sale agreed;
6. verify activity, audit, and outbox records exist;
7. verify no partial state remains from the failed request.

Do not rely primarily on EF's in-memory provider for behavior that depends on PostgreSQL transactions, constraints, or concurrency.

## 22. Decision rules

When adding backend code:

1. Start from the business use case rather than a generic service.
2. Keep grouped Minimal API endpoints thin and explicit; enforce HTTP access policies at the API boundary.
3. Colocate the application operation, its inputs and results, and any validation specific to the use case.
4. Put behavior intrinsic to a domain object in that object; use domain services for business behavior that does not naturally belong to one object.
5. Use repositories for meaningful command-side aggregate persistence.
6. Use authorized direct projections for read-only screen and API models.
7. Commit immediate workflow state once through the unit of work; enforce concurrency-sensitive invariants separately.
8. Put durable asynchronous side effects in the outbox.
9. Keep database, storage, HTTP, and provider details out of Domain.
10. Add abstractions only when they protect a real boundary or communicate meaningful intent.

This structure is intended to provide clear business ownership and long-term maintainability without introducing microservices or unnecessary framework machinery.

### Component naming guidelines

Name components according to their primary responsibility, using the following conventions as guidance rather than strict architectural rules.

- **`Handler`** — Handles a specific request, command, or event. May coordinate an entire use case. E.g., `AcceptOfferHandler`.
- **`Service`** — Performs business operations that do not naturally belong to a single domain object. E.g., `PricingService`.
- **`Manager`** — Manages resources, state, or lifecycles over time. E.g., `SessionManager`.
- **`Repository`** — Encapsulates the persistence and retrieval of domain objects. E.g., `OfferRepository`.
- **`Endpoints`** — Groups related Minimal API routes, delegates application operations, and returns HTTP responses. Use `ListingEndpoints` for individual listing operations and `ListingsEndpoints` for collection operations. Follow the [endpoint grouping convention](#endpoint-groups) when adding a group.
- **`Controller`** — Serves the corresponding HTTP role in a controller-based API. E.g., `OfferController`. Do not introduce MVC controllers in e-state merely to follow this naming convention.
- **`Reader`** — Retrieves read-only projections without loading tracked domain entities. E.g., `ListingReader`.
- **`Provider`** — Supplies values, resources, or capabilities while abstracting their source. E.g., `AccessTokenProvider`.
- **`Factory`** — Encapsulates object creation logic. E.g., `OfferFactory`.
- **`Builder`** — Constructs objects incrementally. E.g., `EmailBuilder`.
- **`Adapter`** — Bridges incompatible interfaces. E.g., `LegacyEmailAdapter`.
- **`Gateway`** — Abstracts an external system using application-oriented operations. E.g., `PaymentGateway`.
- **`Client`** — Communicates directly with an external API or system. E.g., `StripeClient`.
- **`Validator`** — Checks whether data satisfies a set of rules. E.g., `CreateOfferValidator`.
- **`Mapper`** — Transforms data between representations. E.g., `OfferMapper`.
- **`Resolver`** — Selects an appropriate value, object, or implementation based on context. E.g., `TenantResolver`.
- **`Coordinator`** — Orchestrates multiple operations into a workflow. E.g., `CheckoutCoordinator`.
- **`Middleware`** — Intercepts a processing pipeline to apply shared behavior. E.g., `RequestLoggingMiddleware`.
- **`Worker`** — Executes background jobs or ongoing processing. E.g., `ExpiredOfferWorker`.
- **`Utility`** — Provides cohesive, reusable functionality with no natural object owner. E.g., `DateTimeUtility`.

Responsibilities may overlap. Choose the name that best communicates the component's intent. An `AcceptOfferHandler` can coordinate an entire workflow without becoming a `Coordinator`.

Keep behavior within domain objects when it naturally belongs there. Do not introduce components, abstractions, or architectural layers solely to satisfy these naming conventions.
