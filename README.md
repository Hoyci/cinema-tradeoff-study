# cinema-tradeoff-study

A distributed systems laboratory built around a cinema ticketing platform.

Exploring:
- CAP Theorem
- PACELC
- ACID and BASE
- Eventual Consistency
- Optimistic and Pessimistic Concurrency Control
- Distributed Transactions and Sagas
- Fault Tolerance and Resilience
- Replication and Network Partitions

Starting as a Modular Monolith and evolving into Microservices.

## Architecture

All modules run in a single process, started by `src/Bilheteria.Api`. It holds the controllers, the startup code and the configuration. Everything else stays in the modules, in `src/modules/<Module>`:

| Project | Responsibility | References |
|---|---|---|
| `<Module>.Application` | Use cases, DTOs and repository interfaces | `Domain`, `Contracts` of other modules |
| `<Module>.Domain` | Entities and business rules | `Shared.Domain` |
| `<Module>.Infrastructure` | `DbContext`, migrations and repositories | `Application`, `Domain` |
| `<Module>.Contracts` (optional) | Interface offered to other modules | None |

Run the API with:

```powershell
dotnet run --project src/Bilheteria.Api
```

### Communication between modules

Modules call each other in process, through interfaces, never over HTTP. A module may only reference another module's `Contracts` project.

For example, `Inventory` checks that a room exists before creating its seats:

1. `Catalog.Contracts` declares `ICatalogModule`.
2. `Catalog.Application` implements it in `CatalogModule`, and `AddCatalogModule` registers it.
3. `Inventory.Application` references `Catalog.Contracts`, and `SeatService` receives `ICatalogModule` in its constructor.

Keep dependencies in one direction: `Inventory` depends on `Catalog`, so `Catalog` must not depend on `Inventory`.

## Creating a new module

The template in `templates/modules` generates the `Application`, `Domain` and `Infrastructure` projects. Run the commands below in PowerShell, from the repository root. The examples create a module called `Orders`.

1. Install the template (once per machine):

   ```powershell
   dotnet new install ./templates/modules
   ```

2. Generate the module:

   ```powershell
   dotnet new cinema-tradeoff-study-module -n Orders -o src/modules/Orders
   ```

3. Add its projects to the solution:

   ```powershell
   dotnet sln add --include-references false (Get-ChildItem src/modules/Orders -Recurse -Filter *.csproj).FullName
   ```

   `--include-references false` is required: without it, the command also tries to add the `Shared` projects, which are already in the solution, and fails.

4. Reference the module from the API:

   ```powershell
   dotnet add src/Bilheteria.Api reference src/modules/Orders/Orders.Infrastructure
   ```

5. Register it in `src/Bilheteria.Api/Program.cs`, with `using Orders.Infrastructure;` at the top:

   ```csharp
   builder.Services.AddOrdersModule(builder.Configuration);
   ```

6. Add an `Orders` connection string to `src/Bilheteria.Api/appsettings.json`.

7. After adding the first entity, create the first migration. See [Database migrations](#database-migrations).

Controllers go in `src/Bilheteria.Api/Controllers`. Each module gets its own database schema, named after the module in lowercase.

The projects inside `templates/modules` do not build in place, because their references only resolve once generated under `src/modules`. Do not add them to the solution.

## Database migrations

Each module has its own `DbContext`, schema and migration history. Migrations live in `<Module>.Infrastructure/Persistence/Migrations`.

The examples use the `Catalog` module. For another module, replace `Catalog` in the path and in the context name:

- `-p` is the project that contains the `DbContext` and the migrations (`Infrastructure`).
- `-s` is the startup project, which provides the connection string. It is always `src/Bilheteria.Api`.
- `--context` picks the `DbContext`, because the API registers one per module.

Run the commands from the repository root. Install the EF Core tool first (once per clone):

```powershell
dotnet tool restore
```

### Creating and applying

1. Change the entity and, if needed, its mapping (`IEntityTypeConfiguration<T>`). A new entity also needs a `DbSet` in the module's `DbContext`.

2. Create the migration, with a name that describes the change:

   ```powershell
   dotnet ef migrations add AddMovieTrailerUrl -p src/modules/Catalog/Catalog.Infrastructure -s src/Bilheteria.Api --context CatalogDbContext -o Persistence/Migrations
   ```

3. Review the generated file, especially if the command warns about possible data loss.

4. With PostgreSQL running, apply it:

   ```powershell
   dotnet ef database update -p src/modules/Catalog/Catalog.Infrastructure -s src/Bilheteria.Api --context CatalogDbContext
   ```

   The API does not apply migrations on startup. This command uses the module's connection string in `src/Bilheteria.Api/appsettings.json`; add `--connection "<connection string>"` to target another database.

5. Commit the migration, its `.Designer.cs` file and the updated `ModelSnapshot`. Do not edit the last two by hand: EF Core uses the snapshot to work out the next migration.

### Listing and undoing

List the migrations and see which ones are pending:

```powershell
dotnet ef migrations list -p src/modules/Catalog/Catalog.Infrastructure -s src/Bilheteria.Api --context CatalogDbContext
```

Remove the last migration, if it has not been applied yet (the database must be running):

```powershell
dotnet ef migrations remove -p src/modules/Catalog/Catalog.Infrastructure -s src/Bilheteria.Api --context CatalogDbContext
```

If it has already been applied to your local database, first go back to the previous migration by name, then remove it. Reverting can delete data, such as the contents of a column the migration added:

```powershell
dotnet ef database update AddShowtimeNoOverlap -p src/modules/Catalog/Catalog.Infrastructure -s src/Bilheteria.Api --context CatalogDbContext
```

Once a migration has been shared or applied to other databases, do not remove it. Create a new migration that reverts the change.

### Custom SQL

EF Core has no API for some PostgreSQL features, such as `EXCLUDE` constraints, triggers and views. For those, create a migration without changing the model and write the SQL with `migrationBuilder.Sql(...)`, both in `Up` and in `Down`. See `AddShowtimeNoOverlap` in the Catalog module for an example.
