# e-state API

The backend for **e-state**, an Irish property sales platform.

## Prerequisites

Make sure you have the following tools installed.

- .NET 10 SDK
- Docker with Docker Compose
- GNU Make
- A shell that provides `sh`, such as Git Bash on Windows

Make sure `make` and `sh` are on your PATH, then start Docker.

## Technologies

- **C# and ASP.NET Core Minimal APIs** on .NET 10
- **PostgreSQL 18** with Entity Framework Core and Npgsql
- **OpenAPI and Swagger UI** for interactive API documentation
- **Docker Compose and GNU Make** for local development
- **xUnit and GitHub Actions** for testing and CI

## Quick start

Configure the development connection string once from the repository root.

```sh
dotnet user-secrets set "ConnectionStrings:PostgreSql" "Host=localhost;Port=5432;Database=e_state_dev;Username=e_state;Password=e_state_dev_password" --project src/EState.Api
```

On a fresh local database, create the schema and load the sample data. **`make db-reset` deletes any existing data in the local development schema.**

```sh
make db-reset
make db-seed
```

Start PostgreSQL and the API.

```sh
make run
```

On subsequent starts, run `make run` again. Use `make test` to run the tests and `make help` to list the available commands.

### Uploaded files

Development saves uploaded files in `files/`, set by `Storage:Directory`. `make db-reset` does not clear it.

### Authentication provider

`make run` uses the Development environment. Its `Authentication:Provider` setting selects the local login handler, which signs in the seeded user whose `identity_id` matches `Authentication:Development:IdentityId` without external credentials. This handler accepts no password. Keep the development API local. Startup rejects the development provider in every other environment.

To sign in as another seeded user, set the environment variable `Authentication__Development__IdentityId` (for example `niamh-kelly`), restart the API, then sign out and sign in again.

`OpenIdConnect` is the default outside development. To use Entra locally, set `Authentication:Provider` to `OpenIdConnect` in .NET user secrets. Configure `Authority`, `ClientId` and `ClientSecret` under `Authentication:IdentityProvider`. Keep credentials out of tracked settings files.

To sign in through Entra as the seeded user Michael Grinnell, set `MICHAEL_IDENTITY_ID` to your Entra `sub` claim in an untracked `.env` file at the repository root, then run `make db-reset` and `make db-seed`. Without it, Michael keeps the identity `michael-grinnell`.

### Explore the API

With the API running, open [Swagger UI](http://localhost:5165/swagger) to browse the endpoints, view request and response details, and send requests with **Try it out**. The [OpenAPI JSON](http://localhost:5165/openapi/v1.json) is also available. Both are enabled in the Development environment.

To try `GET /api/listing/{id}`, use the seeded apartment listing ID `40000000-0000-4000-8000-000000000001`.

Import the [Postman collection](tools/postman/e-state-api.postman_collection.json) to send requests to the local API. The collection defaults to `http://localhost:5165` and uses the seeded apartment for `listingId`.

The **Create listing** request requires sign-in. A successful request creates a draft for the signed-in user and returns `201 Created` with the full listing in the response body and a `Location` header pointing to it.

## Formatting and linting

After `make restore`, run `make format` to fix C# formatting or `make check` to verify formatting and build with analyzers.
Rules live in [`.editorconfig`](.editorconfig).

## Further documentation

- [Authentication and account lookup](docs/authentication.md)
- [Architecture](docs/architecture.md)
