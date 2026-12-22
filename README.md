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

## Creating a new module

Every module lives in `src/modules/<Module>` and has four projects:

| Project | Responsibility | References |
|---|---|---|
| `<Module>.Api` | Controllers and application startup | `Infrastructure`, `Shared.Api` |
| `<Module>.Application` | Use cases, DTOs and repository interfaces | `Domain` |
| `<Module>.Domain` | Entities and business rules | `Shared.Domain` |
| `<Module>.Infrastructure` | `DbContext`, migrations and repositories | `Application`, `Domain` |

The template in `templates/modules` generates this structure. Run the commands below in PowerShell, from the repository root.

1. Install the template (once per machine):

   ```powershell
   dotnet new install ./templates/modules
   ```

2. Generate the module, replacing `Inventory` with the module name:

   ```powershell
   dotnet new cinema-tradeoff-study-module -n Inventory -o src/modules/Inventory
   ```

3. Add its projects to the solution:

   ```powershell
   dotnet sln add --include-references false (Get-ChildItem src/modules/Inventory -Recurse -Filter *.csproj).FullName
   ```

   `--include-references false` is required: without it, the command also tries to add the `Shared` projects, which are already in the solution, and fails.

4. Check the connection string in `src/modules/Inventory/Inventory.Api/appsettings.json`.

5. After adding the first entity, create the first migration. See [Database migrations](#database-migrations).

Each module gets its own database schema, named after the module in lowercase, and its own ports in `launchSettings.json`.

The projects inside `templates/modules` do not build in place, because their references only resolve once generated under `src/modules`. Do not add them to the solution.

## Database migrations

Each module has its own `DbContext`, schema and migration history. Migrations live in `<Module>.Infrastructure/Persistence/Migrations`.

The examples use the `Catalog` module. For another module, replace `Catalog` in both paths:

- `-p` is the project that contains the `DbContext` and the migrations (`Infrastructure`).
- `-s` is the startup project, which provides the connection string (`Api`).

Run the commands from the repository root. Install the EF Core tool first (once per clone):

```powershell
dotnet tool restore
```

### Creating and applying

1. Change the entity and, if needed, its mapping (`IEntityTypeConfiguration<T>`). A new entity also needs a `DbSet` in the module's `DbContext`.

2. Create the migration, with a name that describes the change:

   ```powershell
   dotnet ef migrations add AddMovieTrailerUrl -p src/modules/Catalog/Catalog.Infrastructure -s src/modules/Catalog/Catalog.Api -o Persistence/Migrations
   ```

3. Review the generated file, especially if the command warns about possible data loss.

4. With PostgreSQL running, apply it:

   ```powershell
   dotnet ef database update -p src/modules/Catalog/Catalog.Infrastructure -s src/modules/Catalog/Catalog.Api
   ```

   The API does not apply migrations on startup. This command uses the connection string in the module's `appsettings.json`; add `--connection "<connection string>"` to target another database.

5. Commit the migration, its `.Designer.cs` file and the updated `ModelSnapshot`. Do not edit the last two by hand: EF Core uses the snapshot to work out the next migration.

### Listing and undoing

List the migrations and see which ones are pending:

```powershell
dotnet ef migrations list -p src/modules/Catalog/Catalog.Infrastructure -s src/modules/Catalog/Catalog.Api
```

Remove the last migration, if it has not been applied yet (the database must be running):

```powershell
dotnet ef migrations remove -p src/modules/Catalog/Catalog.Infrastructure -s src/modules/Catalog/Catalog.Api
```

If it has already been applied to your local database, first go back to the previous migration by name, then remove it. Reverting can delete data, such as the contents of a column the migration added:

```powershell
dotnet ef database update AddShowtimeNoOverlap -p src/modules/Catalog/Catalog.Infrastructure -s src/modules/Catalog/Catalog.Api
```

Once a migration has been shared or applied to other databases, do not remove it. Create a new migration that reverts the change.

### Custom SQL

EF Core has no API for some PostgreSQL features, such as `EXCLUDE` constraints, triggers and views. For those, create a migration without changing the model and write the SQL with `migrationBuilder.Sql(...)`, both in `Up` and in `Down`. See `AddShowtimeNoOverlap` in the Catalog module for an example.
