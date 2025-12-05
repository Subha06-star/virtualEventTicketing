# VirtualEventTicketingSystem (PostgreSQL, Full)

This is an ASP.NET Core MVC sample project configured to use **PostgreSQL** via EF Core Npgsql provider
and wired with ASP.NET Identity for user management.

## Quick setup (local)

1. Install .NET 8 SDK.
2. Install PostgreSQL (or run via Docker):
   ```bash
   docker run --name pg -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=eventsdb -p 5432:5432 -d postgres
   ```
3. Update `appsettings.json` connection string if needed.
4. Restore, create migrations, and update database:
   ```bash
   dotnet restore
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add Init
   dotnet ef database update
   dotnet run
   ```
5. Open http://localhost:5000

Seed data runs automatically on first startup.
